Describe 'Shipped examples' {
    BeforeDiscovery {
        $examplesPath = Join-Path $PSScriptRoot '..\..\Examples'
        $exampleFiles = @(Get-ChildItem -Path $examplesPath -Recurse -Filter '*.ps1' | ForEach-Object {
                @{ Name = $_.Name; Path = $_.FullName }
            })
    }

    BeforeAll {
        Get-Module MessageX, MessageX.PowerShell | Remove-Module -Force -ErrorAction SilentlyContinue
        Import-Module "$PSScriptRoot\..\MessageX\MessageX.psd1" -Force
    }

    It '<Name> uses only commands and parameters that exist' -ForEach $exampleFiles {
        $tokens = $null
        $parseErrors = $null
        $ast = [System.Management.Automation.Language.Parser]::ParseFile($Path, [ref] $tokens, [ref] $parseErrors)
        $parseErrors | Should -BeNullOrEmpty

        $problems = foreach ($call in $ast.FindAll({ param($node) $node -is [System.Management.Automation.Language.CommandAst] }, $true)) {
            $name = $call.GetCommandName()
            if (-not $name -or $name -notmatch '^\w+-\w+$') {
                continue
            }
            $command = Get-Command -Name $name -ErrorAction SilentlyContinue
            if (-not $command) {
                "$name does not exist"
                continue
            }
            foreach ($element in $call.CommandElements) {
                if ($element -is [System.Management.Automation.Language.CommandParameterAst] -and
                    -not (@($command.Parameters.Keys) -like "$($element.ParameterName)*")) {
                    "$name has no parameter -$($element.ParameterName)"
                }
            }
        }
        $problems | Should -BeNullOrEmpty
    }
}
