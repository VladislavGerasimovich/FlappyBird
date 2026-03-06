using System;
using UnityEngine;

namespace FlappyBird.CodeBase.Character
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BirdCollisionHandler))]
    public class Bird : MonoBehaviour, IPlayer
    {
        [SerializeField] private float tapForce;

        private Rigidbody2D _rigidbody;
        private BirdCollisionHandler _birdCollisionHandler;
        private IPlayer _playerImplementation;

        public event Action OnDeathEvent;
        public event Action OnResetEvent;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _birdCollisionHandler = GetComponent<BirdCollisionHandler>();
            _birdCollisionHandler.OnCollisionDetected += ProcessCollision;
        }

        private void OnDestroy()
        {
            _birdCollisionHandler.OnCollisionDetected -= ProcessCollision;
        }

        public void Jump()
        {
            _rigidbody.velocity = Vector2.zero;
            _rigidbody.AddForce(Vector2.up * tapForce, ForceMode2D.Force);
        }

        public void Revive()
        {
            _rigidbody.velocity = Vector2.zero;
            transform.position = Vector2.zero;
            OnResetEvent?.Invoke();
        }

        public void Die()
        {
            OnDeathEvent?.Invoke();
        }

        private void ProcessCollision(IInteractable interactable)
        {
            if (interactable is Pipe || interactable is Ground)
                Die();
        }
    }
}