using LexerTestProj;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LexicalAnalyzer.Tests
{
    public class LexerMockTests
    {
        // 3 сценарії, один з яких генерує виключення
        [Fact]
        public void AnalyzeFile_Scenarios_IncludingExceptionGeneration()
        {
            // Arrange
            var mockReader = new Mock<IFileReader>();

            // Сценарій 1: Файл існує
            mockReader.Setup(r => r.Exists("good.vb")).Returns(true);
            mockReader.Setup(r => r.ReadAllText("good.vb")).Returns("Dim x = 5");

            // Сценарій 2: Файлу немає
            mockReader.Setup(r => r.Exists("missing.vb")).Returns(false);

            // Сценарій 3: Помилка читання
            mockReader.Setup(r => r.Exists("corrupted.vb")).Returns(true);
            mockReader.Setup(r => r.ReadAllText("corrupted.vb")).Throws(new IOException("Disk error"));

            var lexer = new LexerService(mockReader.Object);

            // Act & Assert для Сценарію 1
            var tokens = lexer.AnalyzeFile("good.vb");
            Assert.NotEmpty(tokens);

            // Act & Assert для Сценарію 2
            Assert.Throws<FileNotFoundException>(() => lexer.AnalyzeFile("missing.vb"));

            // Act & Assert для Сценарію 3
            Assert.Throws<IOException>(() => lexer.AnalyzeFile("corrupted.vb"));
        }

        // перевірка того, що методи було викликано певну кількість разів та в певному порядку
        [Fact]
        public void AnalyzeFile_ShouldCallMethods_InSpecificOrder_AndSpecificNumberOfTimes()
        {
            // Arrange
            var mockReader = new Mock<IFileReader>(MockBehavior.Strict);
            var sequence = new MockSequence();

            mockReader.InSequence(sequence).Setup(r => r.Exists("test.vb")).Returns(true);
            mockReader.InSequence(sequence).Setup(r => r.ReadAllText("test.vb")).Returns("Dim i = 1");

            var lexer = new LexerService(mockReader.Object);

            // Act
            lexer.AnalyzeFile("test.vb");

            // Assert
            mockReader.Verify(r => r.Exists("test.vb"), Times.Once);
            mockReader.Verify(r => r.ReadAllText("test.vb"), Times.Once);
        }

        // один зі сценаріїв має використовувати засоби співставлення параметрів (It.Is...)
        [Fact]
        public void AnalyzeFile_ShouldUseArgumentMatching_ToDefineComplexBehavior()
        {
            // Arrange
            var mockReader = new Mock<IFileReader>();

            mockReader.Setup(r => r.Exists(It.Is<string>(path => path.EndsWith(".vb")))).Returns(true);
            mockReader.Setup(r => r.Exists(It.Is<string>(path => path.EndsWith(".txt")))).Returns(false);
            mockReader.Setup(r => r.ReadAllText(It.IsAny<string>())).Returns("");

            var lexer = new LexerService(mockReader.Object);

            // Act & Assert
            var tokens = lexer.AnalyzeFile("code.vb");
            Assert.Empty(tokens);
            Assert.Throws<FileNotFoundException>(() => lexer.AnalyzeFile("notes.txt"));
        }

        // один зі сценаріїв має задавати різні відповіді для кожного наступного виклику методу
        [Fact]
        public void AnalyzeFile_ShouldReturnDifferentResponses_ForConsecutiveCalls()
        {
            // Arrange
            var mockReader = new Mock<IFileReader>();

            // Використовуємо SetupSequence для різних відповідей
            mockReader.SetupSequence(r => r.Exists("dynamic.vb"))
                .Returns(false)
                .Returns(true);

            mockReader.Setup(r => r.ReadAllText("dynamic.vb")).Returns("Dim y = 10");

            var lexer = new LexerService(mockReader.Object);

            // Act & Assert

            // Виклик 1 (мок повертає false)
            Assert.Throws<FileNotFoundException>(() => lexer.AnalyzeFile("dynamic.vb"));

            // Виклик 2 (мок повертає true, читаємо файл)
            var tokens = lexer.AnalyzeFile("dynamic.vb");
            Assert.NotEmpty(tokens);
        }
    }
}
