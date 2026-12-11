using System.Diagnostics;
using Translator.Exceptions;
using Translator.Model.Parsers.Generation;
using Translator.Model.Parsers.Lexis;
using Translator.Model.Parsers.Syntax;
using Translator.Model.Tokens;

namespace Translator.Model
{
    public class TranslatorModel()
    {
        public OutputStream Output = new();
        public string? CurrentFile { get; protected set; } = null;

        public void SaveFile(string content)
        {
            if (CurrentFile == null)
                throw new AppException("Нет открытого файла для сохранения.");

            try
            {
                File.WriteAllText(CurrentFile, content);
            }
            catch (Exception ex)
            {
                throw new AppException("Ошибка при записи исходного кода в файл.\r\n" + ex.Message);
            }
        }

        public string OpenFile(string path)
        {
            string content;
            try
            {
                content = File.ReadAllText(path);
            }
            catch (Exception ex)
            {
                throw new AppException("Ошибка при попытке чтения из файла:\r\n" + ex.Message);
            }

            CurrentFile = path;
            return content;
        }

        public void CloseFile() => CurrentFile = null;

        public void RunCode(string code)
        {
            if (CurrentFile == null)
                throw new AppException("Нет открытого файла для компиляции кода.");
            
            // Translating into masm32 code
            string compiledCode;
            Output.Clear();
            Output.Print("Запуск транслирования...");
            int startTime = Environment.TickCount;
            try
            {
                Output.Print("Лексический анализ... (0/3)");
                List<Token> tokens = LexemeParser.Parse(code);
                Output.Print("Лексический анализ завершён успешно! (1/3)");
                Output.Print("Синтаксический анализ... (1/3)");
                SyntaxParser.Parse(tokens);
                Output.Print("Синтаксический анализ завершён успешно! (2/3)");
                Output.Print("Генерация кода... (2/3)");
                compiledCode = CodeGenerator.GenerateCode(tokens);
                Output.Print("Генерация кода завершена успешно! (3/3)");
            }
            catch (LexicalException le)
            {
                Output.Print(le.Message);
                return;
            }
            catch (SyntaxException se)
            {
                Output.Print(se.Message);
                return;
            }
            catch (GenerationException ge)
            {
                Output.Print(ge.Message);
                return;
            }
            catch (Exception ex)
            {
                throw new AppException("Неизвестная ошибка:\r\n" + ex.Message);
            }

            int finishTime = Environment.TickCount - startTime;
            Output.Print($"Транслирование завершено успешно! (~{finishTime} мс)");

            // Compiling masm code into a .exe
            Output.Print("Создание временного файла для компиляции...");

            string fileName = Path.GetFileNameWithoutExtension(CurrentFile);
            string workingDirectory = Path.GetDirectoryName(Path.GetFullPath(CurrentFile))!;
            string exePath;

            Output.Print($"Компиляция исходного кода в {fileName}.exe...");
            try
            {
                exePath = MasmCompiler.CompileMasmCode(compiledCode, workingDirectory, fileName);
            }
            catch (CompilationException ex)
            {
                throw new AppException("Ошибка во время компиляции:\r\n" + ex.Message);
            }
            if (!File.Exists(exePath))
                throw new AppException("Итоговый .exe файл был не найден.");

            Output.Print($"Компиляция в {exePath} успешно завершена!");

            // Running the exe
            Output.Print($"Запуск {exePath}...");
            Process.Start(exePath);
            Output.Print("Программа запущена!");
        }
    }
}
