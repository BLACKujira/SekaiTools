using AdaptableDialogAnalyzer;
using System;
using System.Collections.Generic;

namespace SekaiTools.Count
{
    [Serializable]
    public class NicknameCountMatrix_ADA : NicknameCountMatrix
    {
        public List<BasicTalkSnippet> talkSnippets;

        public NicknameCountMatrix_ADA(StoryType storyType, long publishedAt) : base(storyType, publishedAt)
        {
        }

        public override BaseTalkData[] GetTalkDatas()
        {
            List<BaseTalkData> baseTalkDatas = new List<BaseTalkData>();
            for (int i = 0; i < talkSnippets.Count; i++)
            {
                BaseTalkData baseTalkData = new BaseTalkData();
                baseTalkData.referenceIndex = talkSnippets[i].refIdx;
                baseTalkData.characterId = talkSnippets[i].speakerId;
                baseTalkData.serif = talkSnippets[i].content;
                baseTalkData.windowDisplayName = talkSnippets[i].displayName;
                baseTalkDatas.Add(baseTalkData);
            }
            return baseTalkDatas.ToArray();
        }

        public override TalkDataWithNicknameCount[] GetTalkDatasWithNicknameCount()
        {
            List<TalkDataWithNicknameCount> talkDatas = new List<TalkDataWithNicknameCount>();
            for (int i = 0; i < talkSnippets.Count; i++)
            {
                TalkDataWithNicknameCount talkData = new TalkDataWithNicknameCount();
                talkData.referenceIndex = talkSnippets[i].refIdx;
                talkData.characterId = talkSnippets[i].speakerId;
                talkData.serif = talkSnippets[i].content;
                talkData.windowDisplayName = talkSnippets[i].displayName;
                talkDatas.Add(talkData);
            }
            for (int i = 1; i < 27; i++)
            {
                for (int j = 1; j < 27; j++)
                {
                    foreach (var index in this[i, j].matchedIndexes)
                    {
                        talkDatas[index].markedCharacterIds.Add(j);
                    }
                }
            }
            return talkDatas.ToArray();
        }
    }
}