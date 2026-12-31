# Keep line numbers for diagnostics and let Roslyn handle nested directives.
function Get-ChannelSource {
    param([string] $Path, [string] $SDLChannel)

    $source = [IO.File]::ReadAllText($Path)
    if ($source.Contains('SDL_PREVIEW')) {
        $options = [Microsoft.CodeAnalysis.CSharp.CSharpParseOptions]::Default
        if ($SDLChannel -eq 'Preview') {
            $options = $options.WithPreprocessorSymbols([string[]]@('SDL_PREVIEW'))
        }
        $root = [Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText($source, $options).GetRoot()
        $inactive = $root.DescendantTrivia() | Where-Object {
            $_.RawKind -eq [int][Microsoft.CodeAnalysis.CSharp.SyntaxKind]::DisabledTextTrivia
        }
        $buffer = [Text.StringBuilder]::new($source)
        foreach ($part in $inactive) {
            $span = $part.Span
            $blank = $part.ToString() -replace '[^\r\n]', ' '
            $null = $buffer.Remove($span.Start, $span.Length).Insert($span.Start, $blank)
        }
        return $buffer.ToString()
    }
    return $source
}
