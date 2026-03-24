namespace Manager_
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using GameplayEllements.Ball;
    using GameplayEllements.Player_;
    using GameplayEllements.Goal;
    using GameplayTools.Classemant_;
    using UnityEngine;
    using Manager_.ui;

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        [SerializeField] private Ball ball;

        [field : SerializeField]
        public Blue Eblue { get; private set; }
        [field : SerializeField]
        public Red Ered { get; private set; }
        [SerializeField] private GameObject playerBlueFab;
        [SerializeField] private GameObject playerRedFab;
        [SerializeField] private GameObject blue_goal;
        [SerializeField] private GameObject red_goal;

        [SerializeField] private int numberOfPlayer;
        [SerializeField] private int classemantType;
        [SerializeField] private Classemant classemant;
        [SerializeField] private int numberOfTurn;
        private int initNumberOfTurn;
        public bool canSwitch = true;
        private List<Vector2> red_classemant;
        private List<Transform> blue_classemant;
     /*   private List<CircleCollider2D> blue_colliders;
        private List<CircleCollider2D> red_colliders;*/


        public Action OnGoal; // Fire by 'Ball'     // Player and Ball should have the same linear Damping
        public Action OnPlayersStopMoving; // Fire by 'Player'

        private void Awake()
        {
            Eblue = new Blue();
            Ered = new Red();
            if (Instance != null & Instance != this) throw new Exception("There is more thane on instance 'GameManager in the scene");
            Instance = this;

            red_classemant = classemant.GetRedClassement();
            blue_classemant = classemant.GetBlueClassement();
            StartCoroutine(CreatPlayers());
        }


        private void Start()
        {
            initNumberOfTurn = numberOfTurn;
            OnPlayersStopMoving += Invers;
            Ered.OnRedGoal += Goal_RedGoal;
            Eblue.OnBlueGoal += Goal_BlueGoal;
        }

        private void Goal_BlueGoal()
        {
            Debug.Log("Red Get One");
            VisualeElement.instance.AddRedScore();
            RepositionPlayers();
            numberOfTurn = initNumberOfTurn;
            //StartWith(Eblue.players);
            SwitchToBlue();
        }
        private void Goal_RedGoal()
        {
            Debug.Log("Blue Get One");
            VisualeElement.instance.AddBlueScore();
            RepositionPlayers();
            numberOfTurn = initNumberOfTurn;
            //StartWith(Ered.players);
            SwitchToRed();
        }

        public void RepositionPlayers()
        {
            ball.ResetBallPos();
            foreach (var player in Eblue.players)
            {
                player.move = true;
            }
            foreach (var player in Ered.players)
            {
                player.move = true;
            }
        }

        private void Invers()
        {
            AutoSwich();
        }
        private IEnumerator CreatPlayers()
        {

            for(int i = 0; i < numberOfPlayer; i++)
            {
                GameObject blueFab = Instantiate(playerBlueFab, blue_classemant[i].position, Quaternion.identity);
                Player p = blueFab.GetComponent<Player>();
                p.initialePosition = blue_classemant[i].position;
                Eblue.players.Add(p);


                GameObject redFab = Instantiate(playerRedFab, red_classemant[i], Quaternion.identity);
                Player pl = redFab.GetComponent<Player>();
                pl.initialePosition = red_classemant[i];
                Ered.players.Add(pl);


                yield return null;

            }

            StartWith(Eblue.players);
        }


        public void StartWith(List<Player> equipe)
        {
            foreach(var player in equipe)
            {
                player.SetIsDrageble(true);
            }
        }
        private void AutoSwich()
        {
            if (canSwitch)
            {
                SwitchToBlue();
                if(numberOfTurn > 0)
                    numberOfTurn--;

                if (numberOfTurn == 0)
                {
                    Debug.Log("Value = zero");
                    canSwitch = !canSwitch;
                    numberOfTurn = initNumberOfTurn;
                    SwitchToRed();
                }
                return;
            }
            if (!canSwitch)
            {
                SwitchToRed();
                if (numberOfTurn > 0)
                    numberOfTurn--;
                if (numberOfTurn == 0)
                {
                    canSwitch = !canSwitch;
                    numberOfTurn = initNumberOfTurn;
                    SwitchToBlue();
                }
                return;
            }
        }
        public void SwitchToBlue()
        {
                    Debug.Log("In Blue");
            foreach(var player in Eblue.players)
            {
                if (!player.GetIsDrageble())
                {
                    player.SetIsDrageble(true);
                }
                /*else
                {
                    Debug.Log("SwitchToBlue firt Foreach loop breaks. Maybe some bug will apears");
                    break;
                }*/
            }

            foreach(var player in Ered.players)
            {
                if (player.GetIsDrageble())
                {

                    player.SetIsDrageble(false);
                }
                /*else
                {
                    Debug.Log("SwitchToBlue second Foreach loop breaks. Maybe some bug will apears");
                    break;
                }*/




            }
        }
        public void SwitchToRed()
        {
        
            foreach(var player in Ered.players)
            {
                if (!player.GetIsDrageble())
                    player.SetIsDrageble(true);
               /* else
                {
                    Debug.Log("SwitchToRed first Foreach loop breaks. Maybe some bug will apears");
                    break;

                }*/

            }
            foreach (var player in Eblue.players)
            {
                if (player.GetIsDrageble())
                    player.SetIsDrageble(false);
                /*else  // To save resurce but some bugs apears :)
                {
                    Debug.Log("SwitchToRed second Foreach loop breaks. Maybe some bug will apears");
                    break;
                }*/

            }

        }

        public void SwitchNone()
        {
            foreach (var player in Eblue.players)
            {
                player.SetIsDrageble(false);
            }

            foreach (var player in Ered.players)
            {
                player.SetIsDrageble(false);
            }
        }

    }

    [Serializable]
    public class Equipe 
    {
        private List<Player> player;
        private Goal goal;
        public Equipe(List<Player> player, Goal goal)
        {
            this.player = player;
            this.goal = goal;
        }
    }

    [Serializable]
    public class Blue 
    {
        public List<Player> players;
   

        public Action OnBlueGoal;
        public Blue()
        {
            players = new List<Player>();
        }
    }
    [Serializable]
    public class Red 
    {
        public List<Player> players;
        public Action OnRedGoal;
        public Red()
        {
            players = new List<Player>();
        }
    }
}

    