using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace PixoVR.Apex
{
    internal class PixoWindowsPlatformUtilities : PixoGenericPlatformUtilities
    {
        public PixoWindowsPlatformUtilities() : base()
        {
        }

        public override bool OpenURL(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                ApexLog.Warning(nameof(PixoWindowsPlatformUtilities), "Url is empty or null.");
                return false;
            }

            Application.OpenURL(url);
            Application.Quit();
            return true;
        }

        public override bool OpenApplication(string applicationPath, string[] argumentKeys, string[] argumentValues)
        {
            if (!string.IsNullOrEmpty(applicationPath))
            {
                ApexLog.Warning(nameof(PixoWindowsPlatformUtilities), "Application is empty.");
                return false;
            }

            if (!File.Exists(applicationPath))
            {
                ApexLog.Warning(nameof(PixoWindowsPlatformUtilities), $"Application does not exist at {applicationPath}");
                return false;
            }

            int argumentCount = Mathf.Max(argumentKeys.Length, argumentValues.Length);
            if (argumentKeys.Length != argumentValues.Length)
            {
                ApexLog.Warning(nameof(PixoWindowsPlatformUtilities), "The number of argument keys and values are not equal. Extra arguments will not be provided and mapping could be messed up.");
            }

            string arguments = "";
            for (int argumentIndex = 0; argumentIndex < argumentCount; argumentIndex++)
            {
                if (argumentIndex > 0)
                    arguments += " ";

                // We use space here between the key and value as most OS's that are launched with arguments separate by spaces.
                // We also escape our values to ensure that strings containing spaces get captured.
                arguments += $"-{argumentKeys[argumentIndex]} \"{argumentValues[argumentIndex]}\"";
            }

            using (Process process = new Process())
            {
                process.StartInfo.WorkingDirectory = applicationPath;
                process.StartInfo.Arguments = arguments;
                process.StartInfo.FileName = applicationPath;
                process.Start();
            }

            return true;
        }

        public override Dictionary<string, string> ParseApplicationArguments()
        {
#if UNITY_EDITOR
            // We don't want to parse any parameters in the editor as it has its own list of arguments.
            return new Dictionary<string, string>();
#else
            string[] args = System.Environment.GetCommandLineArgs();

            if(args.Length == 2)
            {
                string urlData = args[1];
                return ParseURLArguments(urlData);
            }

            Dictionary<string, string> parameters = new Dictionary<string, string>();

            // We skip the first argument, as it's the executables name.
            for(int argumentIndex = 1; argumentIndex < args.Length; argumentIndex++)
            {
                if (args[argumentIndex].StartsWith('-') && ((argumentIndex + 1) < args.Length))
                {
                    parameters.Add(args[argumentIndex].Remove(0), args[argumentIndex + 1]);
                    argumentIndex++;
                }
            }

            return parameters;
#endif
        }

        public override bool ReadFileAsString(string fileName, out string data)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                ApexLog.Error(nameof(PixoWindowsPlatformUtilities), "File name is null or empty.");
                data = null;
                return false;
            }

            string path = Path.Combine(Application.persistentDataPath, fileName);

            try
            {
                if (!File.Exists(path))
                {
                    ApexLog.Error(nameof(PixoWindowsPlatformUtilities), $"File not found at path: {path}");
                    data = null;
                    return false;
                }

                data = File.ReadAllText(path);
                return true;
            }
            catch (Exception ex)
            {
                ApexLog.Error(nameof(PixoWindowsPlatformUtilities), $"Failed to read file: {path}\nException: {ex.Message}");
                data = null;
                return false;
            }
        }

        public override bool ReadFile(string fileName, out byte[] data)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                ApexLog.Error(nameof(PixoWindowsPlatformUtilities), "File name is null or empty.");
                data = null;
                return false;
            }

            string path = Path.Combine(Application.persistentDataPath, fileName);

            try
            {
                if (!File.Exists(path))
                {
                    ApexLog.Error(nameof(PixoWindowsPlatformUtilities), $"File not found at path: {path}");
                    data = null;
                    return false;
                }

                data = File.ReadAllBytes(path);
                return true;
            }
            catch (Exception ex)
            {
                ApexLog.Error(nameof(PixoWindowsPlatformUtilities), $"Failed to read file: {path}\nException: {ex.Message}");
                data = null;
                return false;
            }
        }

        public override bool WriteFile(string fileName, byte[] data)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                ApexLog.Error(nameof(PixoWindowsPlatformUtilities), "File name is null or empty.");
                data = null;
                return false;
            }

            if (data == null || data.Length == 0)
            {
                ApexLog.Error(nameof(PixoWindowsPlatformUtilities), "No data provided to write.");
                return false;
            }

            string path = Path.Combine(Application.persistentDataPath, fileName);

            try
            {
                File.WriteAllBytes(path, data);
                return true;
            }
            catch (Exception ex)
            {
                ApexLog.Error(nameof(PixoWindowsPlatformUtilities), $"Failed to write file at {path}:\n{ex.Message}");
                return false;
            }
        }

        public override bool WriteStringToFile(string fileName, string data, System.Text.Encoding encoding = null)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                ApexLog.Error(nameof(PixoWindowsPlatformUtilities), "File name is null or empty.");
                data = null;
                return false;
            }

            if (data == null || data.Length == 0)
            {
                ApexLog.Error(nameof(PixoWindowsPlatformUtilities), "No data provided to write.");
                return false;
            }

            string path = Path.Combine(Application.persistentDataPath, fileName);

            try
            {
                if(encoding == null)
                {
                    File.WriteAllText(path, data);
                }
                else
                {
                    File.WriteAllText(path, data, encoding);
                }

                return true;
            }
            catch (Exception ex)
            {
                ApexLog.Error(nameof(PixoWindowsPlatformUtilities), $"Failed to write file at {path}:\n{ex.Message}");
                return false;
            }
        }
    }
}