using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SekaiTools.UI.NicknameCountShowcase
{
    public class NCSScene_Pair_TypeC : NCSScene
    {
        private class ResultItem
        {
            public int idA;
            public int idB;
            public int countA;
            public int countB;

            public int Total => countA + countB;

            public ResultItem(int idA, int idB, int countA, int countB)
            {
                this.idA = idA;
                this.idB = idB;
                this.countA = countA;
                this.countB = countB;
            }

            public void Sort()
            {
                if (countA < countB)
                {
                    (idA, idB) = (idB, idA);
                    (countA, countB) = (countB, countA);
                }
            }
        }

        [Serializable]
        private class Settings
        {
            public float holdTime;
            public NCSSceneLanguage language;
            public float scrollSpeed;
            public float moveScrollAfter;
        }

        [Header("Components")]
        public NCSScene_Pair_TypeC_Item[] items = new NCSScene_Pair_TypeC_Item[20];
        public RectTransform scrollContent;
        public Text txtTitle;
        [Header("Settings")]
        public float scrollSpeed = 35f;
        public float moveScrollAfter = 3;
        [Header("Runtime")]
        public float startScrollPosition = 705;

        public override ConfigUIItem[] configUIItems => new ConfigUIItem[]
        {
            new ConfigUIItem_Float("持续时间","场景",()=>holdTime,(value)=>holdTime = value),
            new ConfigUIItem_Float("卷轴速度","卷轴",() => scrollSpeed, x => scrollSpeed = x),
            new ConfigUIItem_Float("卷轴移动延迟","卷轴",() => moveScrollAfter, x => moveScrollAfter = x),
            new ConfigUIItem_Enum<NCSSceneLanguage>("语言","场景",()=>language,(value)=>language = value),
        };

        private void Awake()
        {
            startScrollPosition = scrollContent.anchoredPosition.y;
        }

        public override string GetSaveData()
        {
            Settings settings = new()
            {
                holdTime = holdTime,
                language = language,
                scrollSpeed = scrollSpeed,
                moveScrollAfter = moveScrollAfter
            };
            return JsonUtility.ToJson(settings);
        }

        public override void LoadData(string serializedData)
        {
            try
            {
                Settings settings = JsonUtility.FromJson<Settings>(serializedData);
                holdTime = settings.holdTime;
                language = settings.language;
                scrollSpeed = settings.scrollSpeed;
                moveScrollAfter = settings.moveScrollAfter;
            }
            catch (System.Exception e)
            {
                Debug.LogError(e);
            }
        }

        private IEnumerator EMoveScroll()
        {
            yield return new WaitForSeconds(moveScrollAfter);
            while (true)
            {
                Vector2 anchoredPosition = scrollContent.anchoredPosition;
                anchoredPosition.y = Mathf.MoveTowards(anchoredPosition.y, 0, Time.deltaTime * scrollSpeed);
                scrollContent.anchoredPosition = anchoredPosition;
                yield return 1;
            }
        }

        public override void Refresh()
        {
            List<ResultItem> results = new();
            for (int i = 1; i < 27; i++)
            {
                for (int j = i + 1; j < 27; j++)
                {
                    Count.NicknameCountItem a = countData[i, j];
                    Count.NicknameCountItem b = countData[j, i];
                    results.Add(new(i, j, a.Total, b.Total));
                }
            }

            results.Sort((x, y) => -x.Total.CompareTo(y.Total));
            string totalLabel = null;

            switch (language)
            {
                case NCSSceneLanguage.Chinese:
                    txtTitle.text = "贴贴值排行榜";
                    totalLabel = "合计";
                    break;
                case NCSSceneLanguage.Japanese:
                    txtTitle.text = "てぇてぇ度ランキング";
                    totalLabel = "合計";
                    break;
                case NCSSceneLanguage.English:
                    txtTitle.text = "Pair Closeness Ranking";
                    totalLabel = "Total";
                    break;
            }

            for (int i = 0; i < items.Length; i++)
            {
                var result = results[i];
                result.Sort();
                items[i].SetData(i + 1, result.idA, result.idB, result.countA.ToString(), result.countB.ToString(), $"{totalLabel}\n{result.Total}");
            }
        }

        public override void Play()
        {
            if (!gameObject.activeSelf) return;
            StopAllCoroutines();
            scrollContent.anchoredPosition = new Vector2(scrollContent.anchoredPosition.x, startScrollPosition);
            StartCoroutine(EMoveScroll());
        }
    }
}