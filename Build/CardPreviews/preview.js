// Slack and Discord have no renderer that works offline, so these functions draw the parts that shared cards use.
// Anything else is an error, so an image can never leave out something that the message contains.
const people = { U012AB3CD: 'Anna Nowak', '123456789012345678': 'Anna Nowak' };
const unknown = (provider, type) => { throw new Error(`The ${provider} preview cannot draw '${type}'.`); };

function element(tag, className, ...children) {
    const node = document.createElement(tag);
    if (className) node.className = className;
    node.append(...children.filter(child => child !== null && child !== undefined));
    return node;
}

const formatDate = (date, options) => new Intl.DateTimeFormat('en-US', { timeZone: 'UTC', ...options }).format(date);
const time = date => formatDate(date, { hour: 'numeric', minute: '2-digit' });

function table(className, rows) {
    return element('table', className, ...rows.map((row, index) =>
        element('tr', null, ...row.map(cell => element(index === 0 ? 'th' : 'td', null, cell)))));
}

// Teams: the Adaptive Cards renderer from Microsoft with colors close to the light theme of Teams.
function renderTeams(message) {
    const { content } = message.attachments[0];
    const markdown = window.markdownit({ breaks: false });
    AdaptiveCards.AdaptiveCard.onProcessMarkdown = (text, result) => {
        result.outputHtml = markdown.render(text)
            .replace(/&lt;at&gt;(.*?)&lt;\/at&gt;/g, '<span class="mention">$1</span>');
        result.didProcess = true;
    };
    const color = (value, subtle = '#616161') => ({ default: value, subtle });
    const container = (backgroundColor, text = '#242424') => ({
        backgroundColor,
        borderColor: '#e0e0e0',
        foregroundColors: {
            default: color(text), dark: color('#242424'), light: color('#ffffff'), accent: color('#5b5fc7'),
            attention: color('#c4314b'), good: color('#237b4b'), warning: color('#835c00')
        }
    });
    const card = new AdaptiveCards.AdaptiveCard();
    card.hostConfig = new AdaptiveCards.HostConfig({
        fontFamily: "'Segoe UI', system-ui, sans-serif",
        supportsInteractivity: true,
        fontSizes: { small: 12, default: 14, medium: 16, large: 18, extraLarge: 24 },
        lineHeights: { small: 16, default: 20, medium: 22, large: 24, extraLarge: 32 },
        fontWeights: { lighter: 300, default: 400, bolder: 600 },
        spacing: { small: 8, default: 12, medium: 16, large: 20, extraLarge: 24, padding: 16 },
        separator: { lineThickness: 1, lineColor: '#e0e0e0' },
        containerStyles: {
            default: container('#ffffff'), emphasis: container('#f5f5f5'), accent: container('#e8ebfa'),
            good: container('#e7f2da'), attention: container('#fcf4f6'), warning: container('#fbf6d9')
        },
        actions: {
            maxActions: 6, spacing: 'default', buttonSpacing: 8, actionsOrientation: 'horizontal',
            actionAlignment: 'left', showCard: { actionMode: 'inline', inlineTopMargin: 16 }
        },
        factSet: { title: { weight: 'bolder', wrap: true, maxWidth: 150 }, value: { wrap: true }, spacing: 12 }
    });
    const context = new AdaptiveCards.SerializationContext();
    card.parse(content, context);
    if (context.eventCount > 0) {
        throw new Error(`Teams: ${context.getEventAt(0).message}`);
    }
    return element('div', 'teams-card', card.render());
}

function slackText(text) {
    if (text.type !== 'mrkdwn') {
        return document.createTextNode(text.text);
    }
    const date = /^<!date\^(\d+)\^\{date_short_pretty\} \{time\}\|[^>]*>$/.exec(text.text);
    if (date) {
        const value = new Date(Number(date[1]) * 1000);
        return document.createTextNode(`${formatDate(value, { month: 'short', day: 'numeric', year: 'numeric' })} ${time(value)}`);
    }
    const parts = text.text.split(/(<@\w+>|\*[^*]+\*)/).filter(Boolean).map(part => {
        if (part.startsWith('<@')) return element('span', 'mention', `@${people[part.slice(2, -1)] ?? unknown('Slack', part)}`);
        if (part.startsWith('*')) return element('b', null, part.slice(1, -1));
        return /[<>*]/.test(part) ? unknown('Slack', part) : document.createTextNode(part);
    });
    return element('span', null, ...parts);
}

function slackBlock(block) {
    switch (block.type) {
        case 'header': return element('div', 'header', slackText(block.text));
        case 'section':
            return element('div', 'section',
                block.text && element('div', 'text', slackText(block.text)),
                block.fields && element('div', 'fields', ...block.fields.map(field => element('div', null, slackText(field)))));
        case 'table': return table('table', block.rows.map(row => row.map(cell =>
            cell.type === 'raw_text' ? cell.text : unknown('Slack', cell.type))));
        case 'context': return element('div', 'context', ...block.elements.map(text => element('span', null, slackText(text))));
        case 'actions':
            return element('div', 'actions', ...block.elements.map(action =>
                action.type === 'button' ? element('span', `button ${action.style ?? ''}`, slackText(action.text)) : unknown('Slack', action.type)));
        case 'input':
            if (block.element.type !== 'plain_text_input') unknown('Slack', block.element.type);
            return element('div', 'input',
                element('div', 'label', slackText(block.label), block.optional ? element('span', null, ' (optional)') : null),
                element('div', block.element.multiline ? 'field multiline' : 'field'));
        default: return unknown('Slack', block.type);
    }
}

const renderSlack = message => element('div', 'message',
    element('div', 'avatar', 'MX'),
    element('div', 'content',
        element('div', 'author', element('b', null, 'MessageX'), element('span', 'app', 'APP'), element('span', 'time', '9:42 AM')),
        ...message.blocks.map(slackBlock)));

function discordText(text) {
    return text.split(/(```\n[\s\S]*?\n```|<@\d+>)/).filter(Boolean).map(part => {
        if (part.startsWith('```')) return element('pre', null, part.slice(4, -4));
        if (part.startsWith('<@')) return element('span', 'mention', `@${people[part.slice(2, -1)] ?? unknown('Discord', part)}`);
        const plain = part.replace(/\\([^\w\s])/g, '$1').replace(/\\_/g, '_');
        return element('span', 'text', plain);
    });
}

const discordButton = button => element('span', `button style-${button.style}`, button.label, button.url ? element('span', 'open', '↗') : null);

function discordEmbed(embed) {
    const known = ['title', 'description', 'color', 'timestamp', 'footer', 'fields'];
    Object.keys(embed).filter(key => !known.includes(key)).forEach(key => unknown('Discord', key));
    const footer = [embed.footer?.text, embed.timestamp && `${formatDate(new Date(embed.timestamp), { month: 'numeric', day: 'numeric', year: 'numeric' })}, ${time(new Date(embed.timestamp))}`].filter(Boolean);
    const node = element('div', 'embed',
        embed.title && element('div', 'title', ...discordText(embed.title)),
        embed.description && element('div', 'description', ...discordText(embed.description)),
        embed.fields && element('div', 'fields', ...embed.fields.map(field =>
            element('div', field.inline ? 'inline' : null, element('b', null, ...discordText(field.name)), element('div', null, ...discordText(field.value))))),
        footer.length > 0 && element('div', 'footer', footer.join(' • ')) || null);
    if (embed.color !== undefined) node.style.borderLeftColor = `#${embed.color.toString(16).padStart(6, '0')}`;
    return node;
}

const renderDiscord = message => element('div', 'message',
    element('div', 'avatar', 'MX'),
    element('div', 'content',
        element('div', 'author', element('b', null, 'MessageX'), element('span', 'app', 'APP'), element('span', 'time', '9:42 AM')),
        message.content && element('div', 'description', ...discordText(message.content)),
        ...(message.embeds ?? []).map(discordEmbed),
        ...(message.components ?? []).map(row => row.type === 1
            ? element('div', 'actions', ...row.components.map(button => button.type === 2 ? discordButton(button) : unknown('Discord', button.type)))
            : unknown('Discord', row.type))));

window.showCards = messages => {
    document.querySelector('#teams').append(renderTeams(messages.teams));
    document.querySelector('#slack').append(renderSlack(messages.slack));
    document.querySelector('#discord').append(renderDiscord(messages.discord));
};
