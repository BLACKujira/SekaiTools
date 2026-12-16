using SekaiTools.DecompiledClass;
using System;
using System.Collections.Generic;

namespace SekaiTools.Count
{
    [Serializable]
    public class NicknameCountMatrix_Scenario : NicknameCountMatrix
    {
        public ScenarioSceneData scenarioSceneData;

        public NicknameCountMatrix_Scenario(StoryType storyType, long publishedAt, ScenarioSceneData scenarioSceneData) : base(storyType, publishedAt)
        {
            this.scenarioSceneData = scenarioSceneData;
        }

        public override BaseTalkData[] GetTalkDatas()
        {
            List<BaseTalkData> baseTalkDatas = new List<BaseTalkData>();
            if (scenarioSceneData.Snippets == null || scenarioSceneData.TalkData == null) return baseTalkDatas.ToArray();

            for (int i = 0; i < scenarioSceneData.Snippets.Length; i++)
            {
                ScenarioSnippet scenarioSnippet = scenarioSceneData.Snippets[i];
                if (scenarioSnippet.Action != ScenarioSnippet.ActionType.Talk) continue;
                if (scenarioSnippet.ReferenceIndex < 0 || scenarioSnippet.ReferenceIndex >= scenarioSceneData.TalkData.Length) continue;

                ScenarioSnippetTalk scenarioSnippetTalk = scenarioSceneData.TalkData[scenarioSnippet.ReferenceIndex];
                BaseTalkData baseTalkData = new BaseTalkData();
                baseTalkData.referenceIndex = i;
                int characterId = ConstData.GetCharacterId_Scenario(scenarioSnippetTalk);
                baseTalkData.characterId = characterId;
                baseTalkData.windowDisplayName = scenarioSnippetTalk.WindowDisplayName;
                baseTalkData.serif = scenarioSnippetTalk.Body;
                baseTalkDatas.Add(baseTalkData);
            }

            return baseTalkDatas.ToArray();
        }

        public override TalkDataWithNicknameCount[] GetTalkDatasWithNicknameCount()
        {
            List<TalkDataWithNicknameCount> talkDatas = new List<TalkDataWithNicknameCount>();
            if (scenarioSceneData.Snippets == null || scenarioSceneData.TalkData == null) return talkDatas.ToArray();

            Dictionary<int, TalkDataWithNicknameCount> talkDataDictionary = new Dictionary<int, TalkDataWithNicknameCount>();
            for (int i = 0; i < scenarioSceneData.Snippets.Length; i++)
            {
                ScenarioSnippet scenarioSnippet = scenarioSceneData.Snippets[i];
                if (scenarioSnippet.Action != ScenarioSnippet.ActionType.Talk) continue;
                if (scenarioSnippet.ReferenceIndex < 0 || scenarioSnippet.ReferenceIndex >= scenarioSceneData.TalkData.Length) continue;

                ScenarioSnippetTalk scenarioSnippetTalk = scenarioSceneData.TalkData[scenarioSnippet.ReferenceIndex];
                TalkDataWithNicknameCount talkData = new TalkDataWithNicknameCount();
                talkData.referenceIndex = i;
                talkData.markedCharacterIds = new List<int>();
                int characterId;
                if (scenarioSnippetTalk.TalkCharacters.Length <= 0 || scenarioSnippetTalk.TalkCharacters[0].Character2dId == 0)
                    characterId = ConstData.NamaeToId(scenarioSnippetTalk.WindowDisplayName);
                else
                {
                    int character2dId = scenarioSnippetTalk.TalkCharacters[0].Character2dId;
                    characterId = ConstData.MergeVirtualSinger(character2dId);
                    characterId = characterId > 0 && characterId < 27 ? characterId : 0;
                }

                talkData.characterId = characterId;
                talkData.serif = scenarioSnippetTalk.Body;
                talkDatas.Add(talkData);
                talkDataDictionary[talkData.referenceIndex] = talkData;
            }

            for (int i = 1; i < 27; i++)
            {
                for (int j = 1; j < 27; j++)
                {
                    foreach (var index in this[i, j].matchedIndexes)
                    {
                        if (talkDataDictionary.TryGetValue(index, out TalkDataWithNicknameCount talkData))
                            talkData.markedCharacterIds.Add(j);
                    }
                }
            }

            return talkDatas.ToArray();
        }

    }
}