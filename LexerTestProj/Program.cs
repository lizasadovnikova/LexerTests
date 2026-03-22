using LexerTestProj;
using System;

var lexer = new LexerService();

var tokens = lexer.AnalyzeFile("sample.vb");

foreach (var t in tokens)
{
    Console.WriteLine($"{t.Lexeme}  <{t.Type}>  @{t.Line}:{t.Col}");
}