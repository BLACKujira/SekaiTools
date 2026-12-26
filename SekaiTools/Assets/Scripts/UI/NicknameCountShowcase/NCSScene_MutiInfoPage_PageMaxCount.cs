using SekaiTools.Count;
using UnityEngine;
using UnityEngine.UI;

namespace SekaiTools.UI.NicknameCountShowcase
{
    public class NCSScene_MutiInfoPage_PageMaxCount : NCSScene_MutiInfoPage_PageBase
    {
        [Header("Components")]
        public Image imgCharL;
        public Image imgCharR;
        [Header("Settings")]
        public IconSet imgIconSet;

        protected override void SetCharLGraphics(int charId)
        {
            base.SetCharLGraphics(charId);
            imgCharL.sprite = imgIconSet.icons[charId];
        }

        protected override void SetCharRGraphics(int charId)
        {
            base.SetCharRGraphics(charId);
            imgCharR.sprite = imgIconSet.icons[charId];
        }

        public override void Initialize(NicknameCountData nicknameCountData, int charId, NCSSceneLanguage language, NCSPlayerBase player)
        {
            base.Initialize(nicknameCountData, charId, language, player);
            int maxCount = 0;
            int charRId = 1;
            for (int i = 1; i < 27; i++)
            {
                if (i == charId) continue;
                int total = nicknameCountData[charId, i].Total;
                if (total > maxCount) { maxCount = total; charRId = i; }
            }

            int serifCount = nicknameCountData.GetSerifCount(charRId);
            float percent = ((float)maxCount / serifCount);

            switch (language)
            {
                case NCSSceneLanguage.Chinese:
                    titleText.text = $"提及次数最多：{maxCount}次";
                    infoText.text = $@"在 {ConstData.characters[charId].namae} 的 {serifCount} 句台词中
一共提到 {ConstData.characters[charRId].namae} {maxCount} 次，占比 {percent * 100:0.00}%
也就是 {ConstData.characters[charId].namae} 平均 {1 / percent:0.0} 句就会提到一次 {ConstData.characters[charRId].namae}";
                    break;
                case NCSSceneLanguage.Japanese:
                    titleText.text = $"最多言及：{maxCount}回";
                    infoText.text = $@"{ConstData.characters[charId].namae}の全{serifCount}セリフ中
{ConstData.characters[charRId].namae}の名前を呼んだのは合計{maxCount}回（割合 {percent * 100:0.00}%）
つまり平均{1 / percent:0.0}セリフに1回、{ConstData.characters[charRId].namae}の名前を呼んでいます";
                    break;
                case NCSSceneLanguage.English:
                    titleText.text = $"Most Mentioned: {maxCount} times";
                    infoText.text = $@"Across {ConstData.characters[charId].namae}'s {serifCount} lines,
{ConstData.characters[charRId].namae} is mentioned {maxCount} lines in total ({percent * 100:0.00}%).
That's once every {1 / percent:0.0} lines on average.";
                    break;
            }



            SetCharRGraphics(charRId);
        }
    }
}