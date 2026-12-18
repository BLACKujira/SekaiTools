using SekaiTools.SekaiViewerInterface;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SekaiTools.UI.L2DModelDownloader
{
    public class Live2DModelListUpdateItem : MonoBehaviour
    {
        public Text nameText;
        public Text lastUpdateTimeText;
        public Text infoText;
        public Button updateButton;

        bool isUpdating;

        private void Awake()
        {
            Refresh();
        }

        public void Refresh()
        {
            if (nameText != null)
                nameText.text = "model_list.json";

            DateTime? lastUpdated = Live2DModelListManager.LastUpdated;
            if (lastUpdateTimeText != null)
            {
                lastUpdateTimeText.text = lastUpdated.HasValue
                    ? "上次更新日期 : " + lastUpdated.Value.ToString("yyyy-MM-dd HH:mm")
                    : "上次更新日期 : 尚未更新";
            }

            if (updateButton != null)
                updateButton.interactable = !isUpdating;

            if (!Live2DModelListManager.HasCache && infoText != null && string.IsNullOrEmpty(infoText.text))
                infoText.text = "尚未缓存模型列表，请点击更新";
        }

        public void UpdateModelList()
        {
            if (isUpdating) return;
            StartCoroutine(CoUpdateModelList());
        }

        IEnumerator CoUpdateModelList()
        {
            isUpdating = true;
            if (updateButton != null) updateButton.interactable = false;
            if (infoText != null) infoText.text = "正在更新模型列表...";

            yield return Live2DModelListManager.Update(
                error =>
                {
                    if (infoText != null) infoText.text = "更新失败: " + error;
                },
                () =>
                {
                    if (infoText != null) infoText.text = "更新完成";
                });

            isUpdating = false;
            Refresh();
        }
    }
}
