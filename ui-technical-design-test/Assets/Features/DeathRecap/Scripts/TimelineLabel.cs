using System;
using TMPro;
using UnityEngine;

namespace Features.DeathRecap.Scripts
{
    public class TimelineLabel : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text label;

        public void Init(int secondsToDisplay)
        {
            this.label.text = String.Format("{0:N0} s", secondsToDisplay);
        }
    }
}