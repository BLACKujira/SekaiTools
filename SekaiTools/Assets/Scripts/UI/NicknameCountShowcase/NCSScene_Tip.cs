using SekaiTools.DecompiledClass;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace SekaiTools.UI.NicknameCountShowcase
{
    public class NCSScene_Tip : NCSScene, IImageFileReference
    {
        [Header("Components")]
        public Image imgEvLogo;
        public RectTransform rectWindow;
        public Text txtTip;
        public Text txtNote;

        public HashSet<string> RequireImageKeys => new HashSet<string>() { requireEvIconKey };

        public override string Information => base.Information + $" , 图像 {requireEvIconKey}";

        public string requireEvIconKey = string.Empty;
        public override void Refresh()
        {
            int maxEventId = 1;
            maxEventId = player.countData.countMatrix_Event
                .Select(mat => ConstData.IsEventStory(mat.fileName))
                .Where(evInfo => evInfo != null)
                .Select(evInfo => evInfo.eventId)
                .Max();

            MasterEvent ev = null;
            foreach (var masterEvent in player.events)
            {
                if (masterEvent.id == maxEventId)
                {
                    ev = masterEvent;
                    break;
                }
            }

            if (ev != null)
            {
                string imageKey = $"{ev.assetbundleName}_logo";
                requireEvIconKey = imageKey;

                if (player.imageData.ContainsValue(imageKey))
                {
                    imgEvLogo.sprite = player.imageData.GetValue(imageKey);
                }
                else
                {
                    player.imageData.AppendAbstractValue(
                        imageKey,
                        $"{EnvPath.Assets}/event/{ev.assetbundleName}/logo_rip/logo.png");
                }
                switch (language)
                {
                    case NCSSceneLanguage.Chinese:
                        rectWindow.sizeDelta = new Vector2(1050, 310);
                        txtTip.text = @$"统计范围：从开服到第{ev.id}期活动「{ev.name}」的活动剧情、
地图对话、卡面剧情、Live对话；以及主线剧情、自我介绍、
一周年特别剧情及2022愚人节特别剧情。";
                        txtNote.text = "※ 统计采用机械匹配+部分人工复查，不能保证百分百准确";
                        txtTip.fontSize = 26;
                        break;
                    case NCSSceneLanguage.Japanese:
                        rectWindow.sizeDelta = new Vector2(1125, 310);
                        txtTip.text = @$"集計範囲：サービス開始から第{ev.id}回イベント「{ev.name}」までの
イベントストーリー、エリア会話、カードエピソード、
バーチャルライブ会話。およびユニットストーリー、自己紹介、
1周年特別ストーリー、2022年エイプリルフール特別ストーリー。";
                        txtNote.text = "※ 集計結果には多少の誤差が含まれる場合があります";
                        txtTip.fontSize = 26;
                        break;
                    case NCSSceneLanguage.English:
                        rectWindow.sizeDelta = new Vector2(1250, 310);
                        txtTip.text = @$"Scope: From the game's launch through Event #{ev.id} (""{ev.name}""),
including Event Stories, Area Conversations, Card Stories,
and Virtual Live Conversations; plus Unit Stories, Self-Introductions,
1st Anniversary special stories, and 2022 April Fools' special stories.";
                        txtNote.text = "※ Results may contain minor inaccuracies";
                        txtTip.fontSize = 26;
                        break;
                }

            }
            else
            {
                switch (language)
                {
                    case NCSSceneLanguage.Chinese:
                        txtTip.text = "活动信息获取失败\n请尝试将数据表更新到最新版本";
                        break;
                    case NCSSceneLanguage.Japanese:
                        txtTip.text = "イベント情報の取得に失敗しました\nデータテーブルを最新バージョンに更新してください";
                        break;
                    case NCSSceneLanguage.English:
                        txtTip.text = "Failed to retrieve event information\nPlease try updating the data tables to the latest version";
                        break;
                }
            }
        }

        public override void LoadData(string serializedData)
        {
            Settings settings = JsonUtility.FromJson<Settings>(serializedData);
            holdTime = settings.holdTime;
            language = settings.language;
            requireEvIconKey = settings.evImageKey;
        }

        public override string GetSaveData()
        {
            return JsonUtility.ToJson(new Settings(this));
        }

        [System.Serializable]
        public class Settings
        {
            public float holdTime;
            public NCSSceneLanguage language;
            public string evImageKey;

            public Settings(NCSScene_Tip nCSScene_Tip)
            {
                holdTime = nCSScene_Tip.holdTime;
                language = nCSScene_Tip.language;
                evImageKey = nCSScene_Tip.requireEvIconKey;
            }
        }
    }
}
