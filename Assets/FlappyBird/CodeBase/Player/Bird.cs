using System;
using UnityEngine;
using Zenject;

namespace FlappyBird.CodeBase.Character
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bird : MonoBehaviour, IPlayer
    {
        [SerializeField] private float tapForce;

        private Rigidbody2D _rigidbody;

        public event Action OnDeathEvent;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        public void Jump()
        {
            _rigidbody.velocity = Vector2.zero;
            _rigidbody.AddForce(Vector2.up * tapForce, ForceMode2D.Force);
        }
    }
}