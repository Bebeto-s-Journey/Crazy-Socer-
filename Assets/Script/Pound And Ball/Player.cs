using System;
using System.Collections;
using UnityEngine;
using Manager_;
using GameplayTools.Drag_;
using Spine.Unity;

namespace GameplayEllements.Player_
{ 
     public interface IActife
    {
        public bool GetIsDrageble();
        public void SetIsDrageble(bool isDrageble);
        public void Deselecte();
        public void Iselected();

        public Player GetPlayer();
    }

    public interface IKnockeble
    {
        public void Knock();
        public void ReduceResistance(float damageTaken);

        public bool IsAly();
    }

    public enum PlayerClass
    {
        Attaquant,
        Defanceure
    }

    public class Player : MonoBehaviour, IActife, IKnockeble
    {
        public Rigidbody2D rb {  get; private set; }

        public PlayerClass PlayerClass;

        [SerializeField] SkeletonAnimation spAn;
        [SpineAnimation] public string idle;   
        [SpineAnimation] public string charge;   
        [SpineAnimation] public string shoot;   

        [SerializeField] private float resistance = 50;
        [SerializeField] private float force;
        [SerializeField] private float coolDawn = 4f;

         public Collider2D col;

        [SerializeField] private bool isDrageble;  //  If can drag this player
        [SerializeField] private bool isSelected;  // If it's the current that being draged


        public Action OnPlayerIsMoving;

        public bool move = false;
        private void Awake()
        {
        }
        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            DragManager.DragInstance.OnDragCanceled += DragManager_OnDragCanceld;
            SetPlayerClass();
        }

        public float GetForce => force;

        private void DragManager_OnDragCanceld(object sender, EventArgs e)
        {
            Deselecte();
        }


        private void SetPlayerClass()
        {
                force = 15;
                resistance = 40;
        }

        private void FixedUpdate()
        {
            if (move)
            {
                col.enabled = false;    
                ResetPlayerPosition();
            }
            else
            {
                col.enabled = true;

            }
       
            Drag();

            if (isSelected)
            {
                PlayAnimation(charge, true);
            }else
            {
                PlayAnimation(idle, true);
            }
            
        }

        [SpineAnimation] string lastAniation;
        private void PlayAnimation(string animationToPlay, bool loop)
        {
            if(lastAniation == animationToPlay) return;

            spAn.AnimationState.SetAnimation(0, animationToPlay, loop);
            lastAniation = animationToPlay;
        }


        public Player GetPlayer()
        {
            return this;
        }
        public bool GetIsDrageble() => isDrageble; 
        public void SetIsDrageble(bool isDrageble)
        {
            this.isDrageble = isDrageble;    
        }
        public void Iselected()
        {
            isSelected = true;
        }
        public void Deselecte()
        {
            isSelected = false;

        }

        public Vector2 initialePosition;

    

        private void Drag()
        {
            float V = rb.linearVelocity.magnitude;
            if (V <= 0.2f && V > 0f && isSelected)
            {
                Debug.Log("Stoped");
                GameManager.Instance.OnPlayersStopMoving?.Invoke();
                Deselecte();
                PlayAnimation(shoot, true);
            }
          /*  if(V > 1 && isSelected)
            {
                GameManager.Instance.SwitchNone();
            }*/
        }


        private  void ResetPlayerPosition()
        {
            if (initialePosition == null) throw new Exception($"Player {transform.name} 'initialePosition is null");

            if (transform.position.x != initialePosition.x)
            {
                Vector2 direction = (initialePosition - (Vector2)transform.position).normalized;

               rb.MovePosition(rb.position + direction * force * Time.fixedDeltaTime);
            }

            if (Vector2.Distance(transform.position, initialePosition) <= 0.3f)
            {
                move = false;
                rb.linearVelocity = Vector2.zero;
                transform.position = initialePosition;
            }
        }

        // Player Stat 


        private void Idle()
        {
            // Playe Idle Animation 
        }
        private void PreparingToAttaque()
        {
            //Playe Idle Animation 
         
            // Show player Statistique  - May be in separete function 

            // Ready all the need 
        }
        private void Attaquing()
        {
            // take damage if touche 
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (isSelected)
            {
                Debug.Log("Enter"); 
                collision.transform.TryGetComponent(out IKnockeble iknockeble);
                if (iknockeble != null && !iknockeble.IsAly())
                {
                    iknockeble.ReduceResistance(10);
                }

            }
          

        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
        
        }

        public void ReduceResistance(float damageTaken)
        {
            resistance -= damageTaken;
            if(resistance <= 0) 
                Knock();
        }
        public void Knock()
        {
            force = force / 4;
            StartCoroutine(CoolDawn());
        }

        public bool IsAly() => isDrageble;

        private IEnumerator CoolDawn()
        {
            yield return new WaitForSeconds(coolDawn);

                force = force * 4;
        }
    }
}
