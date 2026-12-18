using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;

namespace SekaiTools.SekaiViewerInterface
{
    [Serializable]
    public class Live2DModelInfo
    {
        public string modelName;
        public string modelBase;
        public string modelPath;
        public string modelFile;
    }

    [Serializable]
    public class Live2DModel3File
    {
        public int Version;
        public Live2DModelFileReferences FileReferences;
    }

    [Serializable]
    public class Live2DModelFileReferences
    {
        public string Moc;
        public string Physics;
        public string[] Textures;
    }

    /// <summary>
    /// 管理 SekaiViewer 提供的 live2d/model_list.json 缓存。
    /// </summary>
    public static class Live2DModelListManager
    {
        public const string AssetBucketName = "sekai-live2d-assets";

        public static string AssetBaseUrl => Env.VITE_ASSET_DOMAIN_MINIO + "/" + AssetBucketName;
        public static string ModelListUrl => AssetBaseUrl + "/live2d/model_list.json";
        public static string CachePath => Path.Combine(EnvPath.Config, "live2d_model_list.json");

        public static event Action OnUpdated;

        private static Live2DModelInfo[] models;
        private static Dictionary<string, Live2DModelInfo> defaultModels;
        private static bool loaded;

        public static Live2DModelInfo[] Models
        {
            get
            {
                EnsureLoaded();
                return models ?? new Live2DModelInfo[0];
            }
        }

        public static bool HasCache => File.Exists(CachePath);

        public static DateTime? LastUpdated
        {
            get
            {
                if (!HasCache) return null;
                return File.GetLastWriteTime(CachePath);
            }
        }

        public static bool LoadFromCache(out string error)
        {
            error = null;
            loaded = true;

            if (!File.Exists(CachePath))
            {
                if (models == null)
                    SetModels(new Live2DModelInfo[0]);
                return false;
            }

            try
            {
                string json = File.ReadAllText(CachePath, Encoding.UTF8);
                Live2DModelInfo[] parsed;
                string parseError;
                if (!TryParse(json, out parsed, out parseError))
                {
                    error = parseError;
                    return false;
                }
                SetModels(parsed);
                return true;
            }
            catch (System.Exception e)
            {
                error = e.Message;
                return false;
            }
        }

        public static IEnumerator Update(Action<string> onError = null, Action onSuccess = null)
        {
            using (UnityWebRequest request = UnityWebRequest.Get(ModelListUrl))
            {
                request.timeout = 30;
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success ||
                    request.responseCode < 200 || request.responseCode >= 300)
                {
                    string message = string.IsNullOrEmpty(request.error)
                        ? "HTTP " + request.responseCode
                        : request.error;
                    onError?.Invoke(message);
                    yield break;
                }

                string json = request.downloadHandler.text;
                Live2DModelInfo[] parsed;
                string parseError;
                if (!TryParse(json, out parsed, out parseError))
                {
                    onError?.Invoke(parseError);
                    yield break;
                }

                try
                {
                    string cacheDirectory = Path.GetDirectoryName(CachePath);
                    if (!string.IsNullOrEmpty(cacheDirectory))
                        Directory.CreateDirectory(cacheDirectory);
                    string tempPath = CachePath + ".tmp";
                    File.WriteAllText(tempPath, json, new UTF8Encoding(false));
                    if (File.Exists(CachePath))
                        File.Delete(CachePath);
                    File.Move(tempPath, CachePath);
                }
                catch (System.Exception e)
                {
                    onError?.Invoke(e.Message);
                    yield break;
                }

                SetModels(parsed);
                loaded = true;
                onSuccess?.Invoke();
                OnUpdated?.Invoke();
            }
        }

        public static string[] GetModelBases()
        {
            EnsureLoaded();
            if (defaultModels == null) return new string[0];
            return defaultModels.Keys.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToArray();
        }

        public static Live2DModelInfo GetDefaultModel(string modelBase)
        {
            EnsureLoaded();
            if (string.IsNullOrEmpty(modelBase) || defaultModels == null) return null;
            Live2DModelInfo result;
            defaultModels.TryGetValue(modelBase, out result);
            return result;
        }

        public static string GetModelFileUrl(Live2DModelInfo model)
        {
            if (model == null) return null;
            return GetModelAssetUrl(model, model.modelFile);
        }

        public static string GetModelAssetUrl(Live2DModelInfo model, string relativePath)
        {
            if (model == null || string.IsNullOrEmpty(relativePath)) return null;
            return AssetBaseUrl + "/live2d/model/" + EncodePath(model.modelPath) + "/" + EncodePath(relativePath);
        }

        public static bool IsSafeRelativePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            path = path.Replace('\\', '/');
            if (path.StartsWith("/", StringComparison.Ordinal)) return false;
            if (path.IndexOf(':') >= 0) return false;
            foreach (string part in path.Split('/'))
            {
                if (string.IsNullOrEmpty(part) || part == "." || part == "..")
                    return false;
            }
            return true;
        }

        public static bool IsSafeFileName(string name)
        {
            if (string.IsNullOrEmpty(name) || name == "." || name == "..") return false;
            if (name.IndexOf('/') >= 0 || name.IndexOf('\\') >= 0) return false;
            return name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
        }

        private static void EnsureLoaded()
        {
            if (loaded) return;
            string error;
            if (!LoadFromCache(out error) && !string.IsNullOrEmpty(error))
                Debug.LogWarning("Failed to load cached live2d model list: " + error);
        }

        private static void SetModels(Live2DModelInfo[] newModels)
        {
            models = newModels ?? new Live2DModelInfo[0];
            defaultModels = new Dictionary<string, Live2DModelInfo>();
            foreach (Live2DModelInfo model in models)
            {
                Live2DModelInfo current;
                if (!defaultModels.TryGetValue(model.modelBase, out current) || IsPreferred(model, current))
                    defaultModels[model.modelBase] = model;
            }
        }

        private static bool IsPreferred(Live2DModelInfo candidate, Live2DModelInfo current)
        {
            bool candidateIsBase = candidate.modelName == candidate.modelBase;
            bool currentIsBase = current.modelName == current.modelBase;
            if (candidateIsBase != currentIsBase) return candidateIsBase;

            int candidateVersion = GetVersionNumber(candidate.modelName);
            int currentVersion = GetVersionNumber(current.modelName);
            if (candidateVersion != currentVersion) return candidateVersion > currentVersion;

            int lengthCompare = candidate.modelName.Length.CompareTo(current.modelName.Length);
            if (lengthCompare != 0) return lengthCompare > 0;

            return string.CompareOrdinal(candidate.modelName, current.modelName) > 0;
        }

        private static int GetVersionNumber(string modelName)
        {
            if (string.IsNullOrEmpty(modelName)) return -1;
            Match match = Regex.Match(modelName, @"_t(\d+)");
            int version;
            return match.Success && int.TryParse(match.Groups[1].Value, out version) ? version : -1;
        }

        private static bool TryParse(string json, out Live2DModelInfo[] parsed, out string error)
        {
            parsed = null;
            error = null;
            try
            {
                Live2DModelInfo[] all = JsonHelper.getJsonArray<Live2DModelInfo>(json);
                if (all == null || all.Length == 0)
                {
                    error = "模型列表为空";
                    return false;
                }

                List<Live2DModelInfo> valid = new List<Live2DModelInfo>();
                foreach (Live2DModelInfo model in all)
                {
                    if (model == null) continue;
                    if (!IsSafeFileName(model.modelBase)) continue;
                    if (!IsSafeRelativePath(model.modelPath)) continue;
                    if (!IsSafeRelativePath(model.modelFile)) continue;
                    if (string.IsNullOrEmpty(model.modelName)) continue;
                    valid.Add(model);
                }

                if (valid.Count == 0)
                {
                    error = "模型列表中没有有效条目";
                    return false;
                }

                parsed = valid.ToArray();
                return true;
            }
            catch (System.Exception e)
            {
                error = e.Message;
                return false;
            }
        }

        private static string EncodePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return string.Empty;
            return string.Join("/", path.Replace('\\', '/').Split('/').Select(Uri.EscapeDataString).ToArray());
        }
    }
}
