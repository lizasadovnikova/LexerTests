using LexerTestProj;
using System;

var fileReader = new PhysicalFileReader();
var lexer = new LexerService(fileReader);
var tokens = lexer.AnalyzeFile("sample.vb");

foreach (var t in tokens)
{
    Console.WriteLine($"{t.Lexeme}  <{t.Type}>  @{t.Line}:{t.Col}");
}