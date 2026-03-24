using UnityEngine;
using System;
using GameplayEllements.Player_;
using Manager_.Input_;



namespace GameplayTools.Drag_
{
    public enum DragStyle
    {
        Move,
        Shoot,
        Bowling
    }
    public class DragManager : MonoBehaviour
    {
        private Vector3 initialeTouch;
        private Vector3 currentTouch;
        private Vector2 direction;

         public static DragManager DragInstance { get; private set; }

        [SerializeField] private InputManager inputManager;

        [SerializeField] private bool moveOnDrag;
        [SerializeField] private bool stopOnDrag;
        [SerializeField] private float force;
        [SerializeField] private float cancelDistance = 0.5f;
        public EventHandler OnDragCanceled;
   
        [SerializeField] private float dragDistance;
        private Player playerToMove;
        private void Awake()
        {
            if (DragInstance != null && DragInstance != this) throw new Exception("There is more thane on DragInstance 'DragManager' in  the scene");
            DragInstance = this;
        }

        private void Start()
        {
            inputManager.OnSelected += PlayerInput_OnSelected;
        }

        private void PlayerInput_OnSelected(object sender, PlayerSelectedEventArgs e)
        {
            playerToMove = e.playerToMove;
     
        }
        private void Update()
        {
            if ( playerToMove != null )
            {
                Move(playerToMove.transform);
            }
        }
        public void Move(Transform objectToMove)
        {

            Rigidbody2D rb = Rb(objectToMove);

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    direction = Vector2.zero;
                    initialeTouch = Camera.main.ScreenToWorldPoint(touch.position);
                    initialeTouch.z = 0;

                }
                if (touch.phase == TouchPhase.Moved)
                {
                    if(stopOnDrag) rb.bodyType = RigidbodyType2D.Kinematic;
                    if(moveOnDrag) objectToMove.position += new Vector3(-direction.x * Time.deltaTime, -direction.y * Time.deltaTime, 0);


                    currentTouch = Camera.main.ScreenToWorldPoint(touch.position);
                    currentTouch.z = 0;
                    if((initialeTouch - currentTouch).magnitude <= dragDistance)
                    direction = (initialeTouch - currentTouch);



                }
                if (touch.phase == TouchPhase.Ended)
                {
                    if ((initialeTouch - currentTouch).magnitude > cancelDistance)
                    {
                        rb.bodyType = RigidbodyType2D.Dynamic;
                        rb.AddForce(direction * playerToMove.GetForce, ForceMode2D.Impulse);
                    }
                    else
                    {
                        OnDragCanceled?.Invoke(this, EventArgs.Empty);
                    }

                }
            }
            else
            {
            }

        }
        private Rigidbody2D Rb(Transform T)
        {
            return T.GetComponent<Rigidbody2D>();
        }
   
    
    }

}

