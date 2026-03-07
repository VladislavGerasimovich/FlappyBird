using System;
using UnityEngine;

namespace FlappyBird.CodeBase.Character
{
    public class BirdCollisionHandler : MonoBehaviour
    {
        public event Action<IInteractable> OnCollisionDetected;
        
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent(out IInteractable interactable))
            {
                OnCollisionDetected?.Invoke(interactable);
            }
        }
    }
}