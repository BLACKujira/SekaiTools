using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SekaiTools.UI.NicknameCountShowcase
{
    public class NCSScene_Pair_TypeC_Item : MonoBehaviour
    {
        [Header("Components")]
        public List<Graphic> graphicsCharColor;
        public Text txtAToB;
        public Text txtBToA;
        public Text txtTotal;
        public List<Image> imgCharAIcon;
        public List<Image> imgCharBcon;
        [Header("Settings")]
        public IconSet iconSet;

        public void SetData(int characterAId, int characterBId, string aToBText, string bToAText, string totalText)
        {
            foreach(var graphic in graphicsCharColor)
            {
                graphic.color = ConstData.characters[characterAId].imageColor;
            }

            foreach(var img in imgCharAIcon)
            {
                img.sprite = iconSet.icons[characterAId];
            }
            foreach(var img in imgCharBcon)
            {
                img.sprite = iconSet.icons[characterBId];
            }

            txtAToB.text = aToBText;
            txtBToA.text = bToAText;
            txtTotal.text = totalText;
        }
    }
}