using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.UI.In_Game;
using TeamCrackin.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Game.Scripts.Gameplay.Minimap
{
    public class MinimapManager : Singleton<MinimapManager>
    {
        [Header("Line Renderer Settings")] 
        [SerializeField] private Material lineRendererMaterial;
        public Material LineRendererLineRendererMaterial => lineRendererMaterial;

        [Header("Player")]
        [SerializeField] private Transform playerIcon;
        [SerializeField] private MinimapLocation startingLocation;
        [SerializeField] private MinimapLocation currentLocation;
        [SerializeField] private float moveSpeed = 5;

        [Header("Input")] 
        [SerializeField] private LayerMask layerMask;
        
        private List<MinimapLocation> minimapLocations = new();
        private MinimapLocation hover;
        private MinimapLocation moveTarget;

        private Camera cam;
        private GameManager gameManager;
        private GameState gameState => GameManager.GameState;

        protected override void Awake()
        {
            base.Awake();
            cam = Camera.main;
        }

        private void Start()
        {
            playerIcon.position = startingLocation.transform.position + (Vector3) Vector2.up * 2;
            currentLocation = startingLocation;
        }

        public void RegisterMinimapLocation(MinimapLocation minimapLocation)
        {
            minimapLocations.Add(minimapLocation);
        }
        
        public void UnregisterMinimapLocation(MinimapLocation minimapLocation)
        {
            minimapLocations.Remove(minimapLocation);
        }

        private void Update()
        {
            if(gameState != GameState.Map) return;
            HandleInput();
        }

        private void HandleInput()
        {
            if (moveTarget != null) return;
            
            var mousePos = Mouse.current.position.ReadValue();
            
            Vector3 screenPos = new Vector3(mousePos.x, mousePos.y, 0f);
            
            
            // Perspective kamera için ray kullan
            Ray ray = cam.ScreenPointToRay(mousePos);
            RaycastHit2D hit2D = Physics2D.GetRayIntersection(ray, Mathf.Infinity, layerMask);
            
            if (hit2D.collider != null)
            {
                HandleHoverObject(hit2D.collider);
            }
            else if (hover != null)
            {
                hover.Deselect();
                hover = null;
            }
            

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                ClickOnLocation();
            }
        }
        
        private void CheckHover(Vector2 worldPos)
        {
            Collider2D hit = Physics2D.OverlapPoint(worldPos, layerMask);
            
            if (hit != null)
            {
                HandleHoverObject(hit);
            }
            else if (hover != null)
            {
                hover.Deselect();
                hover = null;
            }
        }
        
        private void HandleHoverObject(Collider2D hit)
        {
            var hitLocation = hit.gameObject.GetComponent<MinimapLocation>();
            
            if (hitLocation != null)
            {
                // Yeni bir location'a hover ediyoruz
                if (hover != hitLocation)
                {
                    // Önceki hover'ı deselect et
                    if (hover != null)
                    {
                        hover.Deselect();
                    }
                    
                    // Yeni hover'ı select et
                    hover = hitLocation;
                    hover.Select();
                }
            }
        }

        private void ClickOnLocation()
        {
            if (hover == null)
            {
                Debug.Log("No hover location");
                return;
            }
            
            // Check if can go there
            if (!currentLocation.HasLink(hover))
            {
                Debug.Log($"No link from {currentLocation.name} to {hover.name}");
                return;
            }
            
            moveTarget = hover;
            StartCoroutine(MoveToLocation());
        }
        
        private IEnumerator MoveToLocation()
        {
            var direction = moveTarget.transform.position - playerIcon.position;
            direction.Normalize();

            while (Vector2.Distance(playerIcon.position, moveTarget.transform.position) > 0.1f)
            {
                playerIcon.position += direction * moveSpeed * Time.deltaTime;
                yield return null;
            }

            playerIcon.position = moveTarget.transform.position;

            var enterNewLocationPopup = UIManager.Instance.ShowPopup<EnterNewLocationPopup>("EnterNewLocationPopup");
            enterNewLocationPopup.UpdateLocationUI("New Location");
            enterNewLocationPopup.SetLocationData(onOk: () => GameManager.Instance.EnterNewLocation());
            
            currentLocation = moveTarget;
            moveTarget = null;
        }
        
        // Debug için
        private void OnDrawGizmos()
        {
            if (hover != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(hover.transform.position, 0.5f);
            }
            
            if (currentLocation != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(currentLocation.transform.position, 0.3f);
            }
        }

        public MinimapLocation GetCurrentLocation()
        {
            return currentLocation;
        }
    }
}