using SekaiTools.Count;
using SekaiTools.DecompiledClass;
using System.Collections.Generic;
using System.IO;

namespace SekaiTools
{
    public class StoryManager_Scenario : StoryManager
    {
        public ScenarioSceneData storyData;

        public StoryManager_Scenario(string filePath, StoryType storyType, ScenarioSceneData scenarioSceneData)
        {
            this.filePath = filePath;
            fileName = Path.GetFileNameWithoutExtension(filePath);
            this.storyType = storyType;
            storyData = scenarioSceneData;
        }

        public override BaseTalkData[] GetTalkDatas()
        {
            List<BaseTalkData> baseTalkDatas = new List<BaseTalkData>();
            if (storyData.Snippets == null || storyData.TalkData == null) return baseTalkDatas.ToArray();

            for (int i = 0; i < storyData.Snippets.Length; i++)
            {
                ScenarioSnippet scenarioSnippet = storyData.Snippets[i];
                if (scenarioSnippet.Action != ScenarioSnippet.ActionType.Talk) continue;
                if (scenarioSnippet.ReferenceIndex < 0 || scenarioSnippet.ReferenceIndex >= storyData.TalkData.Length) continue;

                ScenarioSnippetTalk scenarioSnippetTalk = storyData.TalkData[scenarioSnippet.ReferenceIndex];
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
    }
}