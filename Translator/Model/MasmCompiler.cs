using System.Diagnostics;

namespace Translator.Model
{
    public class MasmCompiler
    {
        private const string ML_PATH = @"\masm32\bin\ml.exe";
        private const string LINK_PATH = @"\masm32\bin\link.exe";

        private static void VerifyMasmInstallation()
        {
            if (!(File.Exists(ML_PATH) && File.Exists(LINK_PATH)))
                throw new CompiliationException("Не найдены .exe файлы компиляции masm32.");
        }

        private static (int ExitCode, string Output) RunProcess(
            string exePath, string arguments, string workingDirectory)
        {
            ProcessStartInfo psi = new()
            {
                FileName = exePath,
                Arguments = arguments,
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using Process proc = new() { StartInfo = psi };
            proc.Start();

            string stdout = proc.StandardOutput.ReadToEnd();
            string stderr = proc.StandardError.ReadToEnd();
            proc.WaitForExit();

            string combined = stdout;
            if (!string.IsNullOrEmpty(stderr))
                combined += (combined.Length > 0 ? "\n" : "") + stderr;

            return (proc.ExitCode, combined);
        }

        public static string CompileMasmCode(string asmCode, string workingDirectory, string fileName)
        {
            VerifyMasmInstallation();

            string targetFile = Path.Combine(workingDirectory, fileName + ".exe");
            string objFile = Path.Combine(workingDirectory, fileName + ".obj");
            string tempAsmFile = Path.Combine(workingDirectory, fileName + ".asm");

            try
            {
                File.WriteAllText(tempAsmFile, asmCode);
            }
            catch (Exception ex)
            {
                throw new CompiliationException("Ошибка при записи исходного кода во временный .asm файл:\r\n" + ex.Message);
            }

            string mlArgs = $"/c /coff \"{tempAsmFile}\"";
            (int mlExit, string mlOut) = RunProcess(ML_PATH, mlArgs, workingDirectory);

            if (mlExit != 0)
                throw new CompiliationException("Ошибка при сборке с ml.exe:\r\n" + mlOut);

            string linkArgs = $"/subsystem:console \"{objFile}\"";
            var (linkExit, linkOut) = RunProcess(LINK_PATH, linkArgs, workingDirectory);

            if (linkExit != 0)
                throw new CompiliationException("Ошибка при сборке с link.exe:\r\n" + linkOut);

            try
            {
                if (File.Exists(objFile))
                    File.Delete(objFile);
                if (File.Exists(tempAsmFile))
                    File.Delete(tempAsmFile);
            }
            catch (Exception e)
            {
                throw new CompiliationException("Не удалось очистить временные файлы:\r\n" + e.Message);
            }

            return targetFile;
        }
    }

    public class CompiliationException(string message) : Exception(MSG_PREFIX + message)
    {
        private const string MSG_PREFIX = "[Ошибка компиляции]: ";
    }
}
