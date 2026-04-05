using System;
using System.IO;
using System.Linq;
using Xunit;
using LexerTestProj;

namespace LexicalAnalyzer.Tests
{
    public class LexerFixture : IDisposable
    {
        public LexerService Lexer { get; private set; }

        public LexerFixture()
        {
            Lexer = new LexerService(new PhysicalFileReader());
        }

        public void Dispose()
        {
        }
    }

    public class LexerTests : IClassFixture<LexerFixture>
    {
        private readonly LexerService _lexer;

        public LexerTests(LexerFixture fixture)
        {
            _lexer = fixture.Lexer;
        }

        // тестовий метод, що тестує виключення
        // (Assert 1/4): Assert.Throws
        [Fact]
        public void AnalyzeFile_ShouldThrowFileNotFoundException_WhenFileIsMissing()
        {
            // Arrange
            string fakePath = "C:\\not_existing_file.vb";

            // Act & Assert
            var exception = Assert.Throws<FileNotFoundException>(() => _lexer.AnalyzeFile(fakePath));

            Assert.Contains("не знайдено", exception.Message);
        }

        // параметризований тестовий метод
        // (Assert 2/4): Assert.Equal
        [Theory]
        [InlineData("DIM", TokenType.KEYWORD)]
        [InlineData("If", TokenType.KEYWORD)]
        [InlineData("+=", TokenType.OPERATOR)]
        [InlineData("123", TokenType.NUMBER_DEC)]
        [InlineData("3.14!", TokenType.NUMBER_FLOAT)]
        public void Classify_ShouldIdentifyTokensCorrectly(string lexeme, TokenType expectedType)
        {
            // Arrange
            var frag = new Frag(lexeme, 1, 1);

            // Act
            var token = _lexer.Classify(frag);

            // Assert
            Assert.Equal(expectedType, token.Type);
        }

        // принаймні 2 складних assert (Приклад 1: для колекцій)
        // (Assert 3/4): Assert.Collection
        [Fact]
        public void AnalyzeSource_ShouldParseVariableDeclaration_IntoCorrectCollection()
        {
            // Arrange
            string code = "Dim i% = 10";

            // Act
            var tokens = _lexer.AnalyzeSource(code);

            Assert.Collection(tokens,
                t => { Assert.Equal(TokenType.KEYWORD, t.Type); Assert.Equal("Dim", t.Lexeme); },
                t => { Assert.Equal(TokenType.IDENT, t.Type); Assert.Equal("i%", t.Lexeme); },
                t => { Assert.Equal(TokenType.OPERATOR, t.Type); Assert.Equal("=", t.Lexeme); },
                t => { Assert.Equal(TokenType.NUMBER_DEC, t.Type); Assert.Equal("10", t.Lexeme); }
            );
        }

        // принаймні 2 складних assert (Приклад 2: для рядків/регулярних)
        // (Assert 4/4): Assert.Matches
        [Fact]
        public void Classify_ShouldIdentifyHexNumbers_AndMatchRegexPattern()
        {
            // Arrange
            var frag = new Frag("&H1A%", 1, 1); // Шістнадцяткове число з суфіксом Integer

            // Act
            var token = _lexer.Classify(frag);

            Assert.Equal(TokenType.NUMBER_HEX, token.Type);
            Assert.Matches(@"^&[Hh][0-9A-Fa-f]+[%&@!#$]?$", token.Lexeme);
        }

        // Додатковий тест для збільшення покриття (парсинг рядків та коментарів)
        [Fact]
        public void AnalyzeSource_ShouldCorrectlyParseStringsAndComments()
        {
            // Arrange
            string code = "\"Hello\" ' This is a comment";

            // Act
            var tokens = _lexer.AnalyzeSource(code);

            // Assert
            Assert.Equal(2, tokens.Count);
            Assert.True(tokens[0].Type == TokenType.STRING);
            Assert.True(tokens[1].Type == TokenType.COMMENT);
        }

        // Тест на багатосимвольні оператори та роздільники
        [Fact]
        public void AnalyzeSource_ShouldParseTwoCharOperators_AndDelims()
        {
            // Arrange
            string code = "<= >= <> += , :";

            // Act
            var tokens = _lexer.AnalyzeSource(code);

            // Assert
            Assert.Contains(tokens, t => t.Lexeme == "<=" && t.Type == TokenType.OPERATOR);
            Assert.Contains(tokens, t => t.Lexeme == "," && t.Type == TokenType.DELIM);
        }

        // Тест на експоненти, вісімкові числа та суфікси
        [Fact]
        public void AnalyzeSource_ShouldParseComplexNumbers()
        {
            // Arrange
            string code = "&O777 2.5e+3 100D2";

            // Act
            var tokens = _lexer.AnalyzeSource(code);

            // Assert
            Assert.Collection(tokens,
                t => { Assert.Equal(TokenType.NUMBER_OCT, t.Type); Assert.Equal("&O777", t.Lexeme); },
                t => { Assert.Equal(TokenType.NUMBER_FLOAT, t.Type); Assert.Equal("2.5e+3", t.Lexeme); },
                t => { Assert.Equal(TokenType.NUMBER_FLOAT, t.Type); Assert.Equal("100D2", t.Lexeme); }
            );
        }

        // Тест на препроцесор та помилкові символи
        [Fact]
        public void AnalyzeSource_ShouldIdentifyPreprocessor_AndErrors()
        {
            // Arrange
            string code = "#Region Start\n ? ~";

            // Act
            var tokens = _lexer.AnalyzeSource(code);

            // Assert
            Assert.Contains(tokens, t => t.Type == TokenType.PREPROCESSOR && t.Lexeme.StartsWith("#"));
            Assert.Contains(tokens, t => t.Type == TokenType.ERROR && t.Lexeme == "?");
            Assert.Contains(tokens, t => t.Type == TokenType.ERROR && t.Lexeme == "~");
        }

        // Успішне читання реального файлу
        [Fact]
        public void AnalyzeFile_ShouldProcessFile_WhenFileExists()
        {
            // Arrange
            string tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, "Dim x = 5");

            try
            {
                // Act
                var tokens = _lexer.AnalyzeFile(tempFile);

                // Assert
                Assert.NotEmpty(tokens);
                Assert.Equal(4, tokens.Count);
            }
            finally
            {
                // Clean up
                File.Delete(tempFile);
            }
        }
    }
}