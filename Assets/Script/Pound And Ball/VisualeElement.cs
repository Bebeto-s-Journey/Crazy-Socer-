using UnityEngine;
using TMPro;
using System;


namespace Manager_.ui
{
    public class VisualeElement : MonoBehaviour
    {

        public static VisualeElement instance { get; private set; }
        int _blueScore = 0;
        int _redScore = 0;
        [SerializeField] private TextMeshProUGUI score;
        [SerializeField] private TextMeshProUGUI type;
        [SerializeField] private Canvas statPanel;
        private void Awake()
        {
            instance = this;
        }
        private void Start()
        {
            score.text = $"{_blueScore} / {_redScore}";
        }

        public void AddBlueScore()
        {
            score.text = $"{++_blueScore} / {_redScore}";
        }
        public void AddRedScore()
        {
            score.text = $"{_blueScore} / {++_redScore}";
        }
    }
}
