using UnityEngine;
using System;
using GameplayEllements.Player_;

namespace Manager_.Input_
{
    public class PlayerSelectedEventArgs : EventArgs
    {
        public Player playerToMove;
        public PlayerSelectedEventArgs(Player playerToMove)
        {
            this.playerToMove = playerToMove;
        }
    }

    public class InputManager : MonoBehaviour
    {

        public delegate void OnPlayerSelected(object sender, PlayerSelectedEventArgs e); 
        public OnPlayerSelected OnSelected;

        [SerializeField] private LayerMask playerLayerMask;
        private bool canHit;
        Player objSeleccted;
        private void Update()
        {
            if(Input.touchCount >= 1)
            {
                Touch touch1 = Input.GetTouch(0);
                Vector3 touch1Position = touch1.position;
                Ray ray = Camera.main.ScreenPointToRay(touch1Position);

                RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, 10, playerLayerMask);

                if( hit.collider & canHit)
                {

                    if(hit.transform.TryGetComponent(out IActife iActifeOG))
                    {
                        if (!iActifeOG.GetIsDrageble())
                        {
                            return;
                        }
                        else
                        {
                            iActifeOG.Iselected();
                        }
                        objSeleccted = iActifeOG.GetPlayer();
                    }


                    if ( objSeleccted.rb == null ) throw new Exception($"The players {hit.transform.name} don't have 'Rigidboy2D' component");
                    canHit = false;
                    OnSelected?.Invoke(this, new PlayerSelectedEventArgs(objSeleccted));

                }
            }
            else
            {
          
                OnSelected?.Invoke(this, new PlayerSelectedEventArgs(null));
                canHit = true;
            }
        }

    }
}
