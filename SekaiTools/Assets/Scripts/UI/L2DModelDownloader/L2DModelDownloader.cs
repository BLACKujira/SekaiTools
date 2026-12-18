using SekaiTools.Live2D;
using SekaiTools.SekaiViewerInterface;
using SekaiTools.UI.Downloader;
using SekaiTools.UI.L2DModelManagement;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace SekaiTools.UI.L2DModelDownloader
{
    public class L2DModelDownloader : MonoBehaviour
    {
        public Window window;
        [Header("Components")]
        public Button btnDownload;
        public L2DModelDownloader_InfoArea infoArea;
        public ButtonGenerator2D buttonGenerator2D;
        public Live2DModelListUpdateItem modelListUpdateItem;
        [Header("Settings")]
        public Color colorEdgeExist;
        [Header("Prefab")]
        public Window downloaderPrefab;

        string selectedModelName;
        public string SelectedModelName => selectedModelName;

        private void Awake()
        {
            Live2DModelListManager.OnUpdated += Refresh;
            string error;
            if (!Live2DModelListManager.LoadFromCache(out error) && !string.IsNullOrEmpty(error))
                Debug.LogWarning("加载模型列表缓存失败：" + error);
            GenerateItem();
        }

        private void OnDestroy()
        {
            Live2DModelListManager.OnUpdated -= Refresh;
        }

        void GenerateItem()
        {
            string[] live2DModels = Live2DModelListManager.GetModelBases();
            buttonGenerator2D.Generate(live2DModels.Length,
                (btn, id) =>
                {
                    L2DModelManagement_Item l2DModelManagement_Item = btn.GetComponent<L2DModelManagement_Item>();
                    l2DModelManagement_Item.Initialize(live2DModels[id]);
                    if (L2DModelLoader.HasModel(live2DModels[id]))
                        l2DModelManagement_Item.imageEdgeColor.color = colorEdgeExist;
                },
                (id) =>
                {
                    selectedModelName = live2DModels[id];
                    infoArea.Refresh();
                });
        }

        public void Refresh()
        {
            buttonGenerator2D.ClearButtons();
            GenerateItem();
        }

        public void Apply()
        {
            string modelBase = SelectedModelName;
            Live2DModelInfo modelInfo = Live2DModelListManager.GetDefaultModel(modelBase);
            if (modelInfo == null)
            {
                WindowController.ShowMessage(Message.Error.STR_ERROR, "未找到模型信息，请先更新模型列表");
                return;
            }

            string model3URL = Live2DModelListManager.GetModelFileUrl(modelInfo);
            string tempFile = Path.GetTempFileName();
            DownloadFileInfo downloadFileInfoIter1 = new DownloadFileInfo(model3URL, tempFile);
            Downloader.Downloader downloaderIter1 = window.OpenWindow<Downloader.Downloader>(downloaderPrefab);
            Downloader.Downloader.Settings settingsIter1 = new Downloader.Downloader.Settings();
            settingsIter1.downloadFiles = new DownloadFileInfo[] { downloadFileInfoIter1 };
            settingsIter1.disableLogView = true;
            downloaderIter1.Initialize(settingsIter1);
            downloaderIter1.OnComplete += () =>
            {
                if (downloaderIter1.HasError)
                {
                    downloaderIter1.EnableLogView();
                    WindowController.ShowMessage(Message.Error.STR_ERROR, "获取模型信息失败");
                    DeleteTempFile(tempFile);
                    return;
                }
                downloaderIter1.window.Close();

                Live2DModel3File model3;
                try
                {
                    model3 = JsonUtility.FromJson<Live2DModel3File>(File.ReadAllText(tempFile));
                }
                catch (System.Exception e)
                {
                    WindowController.ShowMessage(Message.Error.STR_ERROR, "解析模型信息失败：" + e.Message);
                    DeleteTempFile(tempFile);
                    return;
                }
                if (model3 == null || model3.FileReferences == null ||
                    string.IsNullOrEmpty(model3.FileReferences.Moc))
                {
                    WindowController.ShowMessage(Message.Error.STR_ERROR, "模型信息缺少必要的文件引用");
                    DeleteTempFile(tempFile);
                    return;
                }

                string localFolder = Path.Combine(EnvPath.Assets, "live2d", "model", modelBase + "_rip");
                string model3Path = Path.Combine(localFolder, modelBase + ".model3.json");
                List<DownloadFileInfo> downloadFileInfos = new List<DownloadFileInfo>();
                HashSet<string> downloadedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string error;
                if (!AddModelFile(downloadFileInfos, downloadedPaths, modelInfo, localFolder, model3.FileReferences.Moc, out error) ||
                    (!string.IsNullOrEmpty(model3.FileReferences.Physics) &&
                     !AddModelFile(downloadFileInfos, downloadedPaths, modelInfo, localFolder, model3.FileReferences.Physics, out error)))
                {
                    WindowController.ShowMessage(Message.Error.STR_ERROR, "模型文件路径无效：" + error);
                    DeleteTempFile(tempFile);
                    return;
                }
                if (model3.FileReferences.Textures != null)
                {
                    foreach (string textureName in model3.FileReferences.Textures)
                    {
                        if (!AddModelFile(downloadFileInfos, downloadedPaths, modelInfo, localFolder, textureName, out error))
                        {
                            WindowController.ShowMessage(Message.Error.STR_ERROR, "模型贴图路径无效：" + error);
                            DeleteTempFile(tempFile);
                            return;
                        }
                    }
                }

                Downloader.Downloader downloaderIter2 = window.OpenWindow<Downloader.Downloader>(downloaderPrefab);
                Downloader.Downloader.Settings settingsIter2 = new Downloader.Downloader.Settings();
                settingsIter2.downloadFiles = downloadFileInfos.ToArray();
                settingsIter2.disableLogView = true;
                downloaderIter2.Initialize(settingsIter2);
                downloaderIter2.OnComplete += () =>
                {
                    if (downloaderIter2.HasError)
                    {
                        downloaderIter2.EnableLogView();
                        WindowController.ShowMessage(Message.Error.STR_ERROR, "下载模型文件失败");
                        DeleteTempFile(tempFile);
                        return;
                    }
                    downloaderIter2.window.Close();
                    try
                    {
                        Directory.CreateDirectory(localFolder);
                        File.Copy(tempFile, model3Path, true);
                    }
                    catch (System.Exception e)
                    {
                        WindowController.ShowMessage(Message.Error.STR_ERROR, "保存模型信息失败：" + e.Message);
                        DeleteTempFile(tempFile);
                        return;
                    }
                    DeleteTempFile(tempFile);
                    L2DModelLoader.AddLocalModel(model3Path);

                    selectedModelName = null;
                    Refresh();
                    infoArea.Refresh();
                };
                downloaderIter2.StartDownload();
            };
            downloaderIter1.StartDownload();
        }

        bool AddModelFile(List<DownloadFileInfo> downloadFileInfos, HashSet<string> downloadedPaths,
            Live2DModelInfo modelInfo, string localFolder, string relativePath, out string error)
        {
            error = null;
            if (!Live2DModelListManager.IsSafeRelativePath(relativePath))
            {
                error = relativePath ?? string.Empty;
                return false;
            }

            string localPath = Path.Combine(localFolder, relativePath.Replace('/', Path.DirectorySeparatorChar));
            string fullLocalPath = Path.GetFullPath(localPath);
            string fullLocalFolder = Path.GetFullPath(localFolder) + Path.DirectorySeparatorChar;
            if (!fullLocalPath.StartsWith(fullLocalFolder, StringComparison.OrdinalIgnoreCase))
            {
                error = relativePath;
                return false;
            }

            if (downloadedPaths.Add(fullLocalPath))
            {
                downloadFileInfos.Add(new DownloadFileInfo(
                    Live2DModelListManager.GetModelAssetUrl(modelInfo, relativePath),
                    localPath));
            }
            return true;
        }

        static void DeleteTempFile(string path)
        {
            try
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
            }
        }
    }
}
