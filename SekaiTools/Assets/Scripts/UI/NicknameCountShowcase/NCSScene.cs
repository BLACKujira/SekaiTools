using SekaiTools.Count;
using System;
using UnityEngine;

namespace SekaiTools.UI.NicknameCountShowcase
{
    public abstract class NCSScene : MonoBehaviour
    {
        [Serializable]
        public class DefaultSettings
        {
            public float holdTime;
            public NCSSceneLanguage language;

            public DefaultSettings(NCSScene nCSScene)
            {
                holdTime = nCSScene.holdTime;
                language = nCSScene.language;
            }

            public DefaultSettings()
            {
                holdTime = 14;
                language = NCSSceneLanguage.Chinese;
            }
        }

        public string itemName;
        [TextArea]
        public string description;
        public Sprite preview;
        public float holdTime = 14;
        public NCSSceneLanguage language = NCSSceneLanguage.Chinese;
        [System.NonSerialized] public NicknameCountData countData;
        [System.NonSerialized] public NCSPlayerBase player;
        RectTransform _rectTransform;
        public RectTransform rectTransform
        {
            get
            {
                if (!_rectTransform) _rectTransform = GetComponent<RectTransform>();
                return _rectTransform;
            }
        }

        //若此属性不为null，则等待至holdTime和此活动结束，在Refresh之后判断
        protected bool canMoveNext = true;
        public bool CanMoveNext => canMoveNext;

        public virtual string GetSaveData()
        {
            return JsonUtility.ToJson(new DefaultSettings(this));
        }
        public virtual void LoadData(string serializedData)
        {
            try
            {
                DefaultSettings settings = JsonUtility.FromJson<DefaultSettings>(serializedData);
                holdTime = settings.holdTime;
                language = settings.language;
            }
            catch
            {
                try
                {
                    holdTime = float.Parse(serializedData);
                }
                catch
                {
                    Debug.LogWarning("无法加载场景数据，回退到默认值");
                }
            }
        }
        public virtual void NewData() { }
        public virtual ConfigUIItem[] configUIItems => new ConfigUIItem[]
        {
            new ConfigUIItem_Float("持续时间","scene",()=>holdTime,(value)=>holdTime = value),
            new ConfigUIItem_Enum<NCSSceneLanguage>("语言","scene",()=>language,(value)=>language = value),
        };
        public virtual string Information => $"持续时间 {holdTime:0.00}";

        public virtual void Initialize(NCSPlayerBase player)
        {
            this.countData = player.countData;
            this.player = player;
        }
        /// <summary>
        /// 根据场景设置和统计数据刷新场景内容。仅在场景或数据发生变化时调用。
        /// </summary>
        public abstract void Refresh();

        /// <summary>
        /// 播放场景动画。不重新计算或生成场景数据，可用于重复播放。
        /// </summary>
        public virtual void Play() { }
    }
}