using System.Collections.Generic;
using UnityEngine;
using GameHUB;

namespace GameplayTools.Classemant_
{

    [ExecuteInEditMode]
    public class Classemant : MonoBehaviour
    {
        [SerializeField] private List<Presset> pressets = new List<Presset>();
        [SerializeField] private int blue_ClassementType;
        [SerializeField] private int red_ClassementType;

        private void Start()
        {
       
        }

        [ContextMenu("Creat Preset")]
        public void AddPresset()
        {
            pressets.Add(new Presset());
        }
        public List<Transform> GetBlueClassement()
        {
            if (pressets[blue_ClassementType].Positions.Count == 0) throw new System.Exception($"Classemant type {blue_ClassementType} don't existe ");
            return pressets[blue_ClassementType].Positions;
        }
        public List<Vector2> GetRedClassement()
        {
            if (pressets[red_ClassementType].Positions.Count == 0) throw new System.Exception($"Classemant type {red_ClassementType} don't existe ");
            return Mirror.MirrorVector2(pressets[red_ClassementType].Positions);
        }
    }


    [System.Serializable]
    public class Presset
    {
        [SerializeField] private List<Transform> position;

        public List<Transform> Positions => position;
    }
}
