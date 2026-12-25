// Draws the JSON written by Export-Cards.ps1. Usage: node render.mjs <json folder> <image folder>
import { mkdir, readFile, readdir } from 'node:fs/promises';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { chromium } from 'playwright-core';

const [input, output] = process.argv.slice(2);
if (!input || !output) {
    throw new Error('Usage: node render.mjs <json folder> <image folder>');
}
const here = dirname(fileURLToPath(import.meta.url));
const require = createRequire(import.meta.url);
const read = file => readFile(file, 'utf8');
const names = [...new Set((await readdir(input)).filter(file => file.endsWith('.json')).map(file => file.split('.')[0]))].sort();
if (names.length === 0) {
    throw new Error(`No cards found in ${input}.`);
}
await mkdir(output, { recursive: true });

const packageFile = (name, file) => join(dirname(require.resolve(`${name}/package.json`)), file);
const browser = await chromium.launch({
    executablePath: process.env.CARD_PREVIEW_BROWSER || undefined
});
try {
    const context = await browser.newContext({
        viewport: { width: 1400, height: 900 }, deviceScaleFactor: 2, locale: 'en-US', timezoneId: 'UTC', offline: true
    });
    for (const name of names) {
        const page = await context.newPage();
        const errors = [];
        page.on('pageerror', error => errors.push(error.message));
        await page.setContent(await read(join(here, 'preview.html')));
        await page.addScriptTag({ path: packageFile('adaptivecards', 'dist/adaptivecards.min.js') });
        await page.addScriptTag({ path: packageFile('markdown-it', 'dist/browser/markdown-it.umd.min.js') });
        await page.addScriptTag({ path: join(here, 'preview.js') });
        const messages = {};
        for (const provider of ['teams', 'slack', 'discord']) {
            messages[provider] = JSON.parse(await read(join(input, `${name}.${provider}.json`)));
        }
        await page.evaluate(cards => window.showCards(cards), messages);
        if (errors.length > 0) {
            throw new Error(`${name}: ${errors.join('; ')}`);
        }
        await page.locator('#board').screenshot({ path: join(output, `${name}.png`) });
        await page.close();
        console.log(`${name}.png`);
    }
} finally {
    await browser.close();
}
