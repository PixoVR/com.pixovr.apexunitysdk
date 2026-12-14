using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace PixoVR.Apex
{
    internal class PixoGenericPlatformUtilities
    {
        public PixoGenericPlatformUtilities()
        {
        }

        public virtual bool OpenURL(string url)
        {
            return false;
        }

        public virtual bool OpenApplication(string applicationName, string[] argumentKeys, string[] argumentValues)
        {
            return false;
        }

        public virtual Dictionary<string, string> ParseApplicationArguments()
        {
            return null;
        }

        public virtual void CloseCurrentApplication()
        {
            #if UNITY_EDITOR
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
            }
            #else
            Application.Quit();
            #endif
        }

        public virtual Dictionary<string, string> ParseURLArguments(string url)
        {
            url = UnityWebRequest.UnEscapeURL(url);
            string urlData = url.Substring(url.IndexOf('?') + 1);

            if (urlData.Length <= 0)
            {
                return null;
            }

            Dictionary<string, string> parameters = new Dictionary<string, string>();

            // We need to parse out the optional parameter, since it can contain &.
            string[] optionalDataSplit = urlData.Split("optional=");
            if (optionalDataSplit.Length > 1)
            {
                urlData = optionalDataSplit[0];
                string optionalData = optionalDataSplit[1];
                int jsonEndPosition = optionalData.LastIndexOf('}');
                string isolatedOptionalData = optionalData.Substring(0, jsonEndPosition + 1);
                parameters.Add("optional", isolatedOptionalData);

                if(jsonEndPosition < optionalData.Length - 1)
                {
                    string otherData = optionalData.Substring(jsonEndPosition + 1);
                    string baseData = optionalDataSplit[0];
                    if (baseData.Length > 0 && baseData.EndsWith('&'))
                    {
                        baseData = baseData.Remove(baseData.Length - 1, 1);
                    }
                    urlData = baseData + otherData;
                }
            }

            string[] dataArray = urlData.Split('&');

            if (dataArray.Length <= 0)
            {
                return null;
            }

            foreach (string dataElement in dataArray)
            {
                string[] dataParts = dataElement.Split('=', 2);

                if (dataParts.Length <= 1)
                {
                    continue;
                }

                parameters.Add(dataParts[0], dataParts[1]);
            }

            return parameters;
        }

        public virtual bool ReadFileAsString(string fileName, out string data)
        {
            data = null;
            return false;
        }

        public virtual bool ReadFile(string fileName, out byte[] data)
        {
            data = null;
            return false;
        }

        public virtual bool WriteFile(string fileName, byte[] data)
        {
            return false;
        }

        public virtual bool WriteStringToFile(string fileName, string data, System.Text.Encoding encoding = null)
        {
            return false;
        }
    }
}