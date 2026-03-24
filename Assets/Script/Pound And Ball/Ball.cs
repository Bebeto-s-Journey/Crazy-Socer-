

namespace GameplayEllements.Ball
{
    using UnityEngine;
    public class Ball : MonoBehaviour
    {
        public Rigidbody2D rb {  get; private set; }
        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            ResetBallPos();
        }

        public void ResetBallPos()
        {
            transform.position = Vector2.zero;
            rb.linearVelocity = Vector2.zero;

        }



    }
}   
