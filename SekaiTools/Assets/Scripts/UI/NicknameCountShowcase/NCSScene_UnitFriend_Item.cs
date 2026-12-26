using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace SekaiTools.UI.NicknameCountShowcase
{
    public class NCSScene_UnitFriend_Item : MonoBehaviour
    {
        [Header("Components")]
        public NCSScene_UnitFriend_Item_Char[] charItems = new NCSScene_UnitFriend_Item_Char[4];
        public Image imgChar;
        public Graphic[] graphicsCharColor;
        public Text txtTitle;
        public Text txtTimes;
        [Header("Components")]
        public IconSet charImgSet;

        public void Initialize(int charId, Vector2Int[] timesChar, NCSSceneLanguage language)
        {
            imgChar.sprite = charImgSet.icons[charId];
            foreach (var graphic in graphicsCharColor)
            {
                graphic.color = ConstData.characters[charId].imageColor;
            }

            for (int i = 0; i < charItems.Length; i++)
            {
                charItems[i].Initialize(timesChar[i].x, timesChar[i].y);
            }

            string totalText = timesChar
                .Take(charItems.Length)
                .Select(v => v.y)
                .Sum()
                .ToString();

            switch (language)
            {
                case NCSSceneLanguage.Chinese:
                    totalText += " 次";
                    txtTitle.text = "共被提及：";
                    break;
                case NCSSceneLanguage.Japanese:
                    totalText += " 回";
                    txtTitle.text = "言及回数：";
                    break;
                case NCSSceneLanguage.English:
                    totalText += " times";
                    txtTitle.text = "Times Mentioned:";
                    break;
            }

            txtTimes.text = totalText;
        }
    }
}