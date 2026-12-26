using SekaiTools.Count;
using System;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace SekaiTools.UI.NicknameCountShowcase
{
    public class NCSScene_MutiInfoPage_PageMaxIncrease : NCSScene_MutiInfoPage_PageBase
    {
        [Header("Components")]
        public Image imgCharL;
        public Image imgCharR;
        [Header("Settings")]
        public IconSet imgIconSet;

        public override ConfigUIItem[] ConfigUIItems => new ConfigUIItem[]
            {
                new ConfigUIItem_DateTime("上次统计时间","increase",()=>lastTimeCount,value=>lastTimeCount = value)
            };

        DateTime lastTimeCount = new DateTime(2023, 02, 14);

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
            int totalNow = 0;
            int totalPrev = 0;
            int maxIncrease = 0;
            int charRId = 1;
            NicknameCountMatrix[] countMatricesLastTime = nicknameCountData.GetMatricesBefore(lastTimeCount);
            for (int i = 1; i < 27; i++)
            {
                if (i == charId) continue;
                int total = nicknameCountData[charId, i].Total;
                int totalLastTime = countMatricesLastTime.Sum(mat => mat[charId, i].Times);
                int increase = total - totalLastTime;
                if (increase > maxIncrease)
                {
                    maxIncrease = increase;
                    totalNow = total;
                    totalPrev = totalLastTime;
                    charRId = i;
                }
            }

            switch (language)
            {
                case NCSSceneLanguage.Chinese:
                    string dateZh = lastTimeCount.ToString("yyyy年M月", CultureInfo.InvariantCulture);
                    titleText.text = $"增长次数最多：{maxIncrease}次";
                    infoText.text = $@"从上次 {dateZh} 统计到现在
{ConstData.characters[charId].namae} 提到 {ConstData.characters[charRId].namae} 的次数从 {totalPrev} 增长到 {totalNow}
共增长了 {totalNow - totalPrev} 次";
                    break;
                case NCSSceneLanguage.Japanese:
                    string dateJa = lastTimeCount.ToString("yyyy年M月", CultureInfo.InvariantCulture);
                    titleText.text = $"言及回数が最も伸びた：{maxIncrease}回";
                    infoText.text = $@"前回の統計（{dateJa}）から現在までに
{ConstData.characters[charId].namae}が{ConstData.characters[charRId].namae}の名前を呼んだ回数は
{totalPrev}回から{totalNow}回に増えました（+{totalNow - totalPrev}回）";
                    break;
                case NCSSceneLanguage.English:
                    string dateEn = lastTimeCount.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
                    titleText.text = $"Largest Increase: +{maxIncrease} mentions";
                    infoText.text = $@"Since the last count ({dateEn}),
{ConstData.characters[charId].namae}'s mentions of {ConstData.characters[charRId].namae} 
rose from {totalPrev} to {totalNow} (+{totalNow - totalPrev}).";
                    break;
            }

            SetCharRGraphics(charRId);
        }
    }
}