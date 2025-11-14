using System.Collections;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.Scripts.Gameplay.Dice
{
    public class DiceCannon : MonoBehaviour
    {
        [Header("Cannon")] 
        [SerializeField] private Transform cannon;
        
        [Header("Rotation Settings")]
        [SerializeField] private float rotationSpeed = 100f;
        [SerializeField] private float smoothSpeed = 5f;
        
        [Header("Rotation Limits")]
        [SerializeField] private float minZRotation = 90f;
        [SerializeField] private float maxZRotation = 150f;
        [SerializeField] private float minYRotation = -60f;
        [SerializeField] private float maxYRotation = 60f;
        
        [Header("Visual Feedback")]
        [SerializeField] private bool showGizmos = true;
        [SerializeField] private Color gizmoColor = Color.yellow;
        [SerializeField] private float gizmoLength = 5f;

        [Header("Shooting")] 
        [SerializeField] private DiceController3D diceToShoot;    
        [SerializeField] private Transform spawnPoint;    
        [SerializeField] private Transform loadedPoint;    
        [SerializeField] private float shootSpeed;
        [SerializeField] private float shootSpeedMin;
        [SerializeField] private float shootSpeedMax;

        [Header("Feedbacks")] 
        [SerializeField] private MMF_Player shootFeedback;
        [SerializeField] private Slider powerSlider;
        
        private bool isDragging = false;
        private Vector3 lastMousePosition;
        private float currentYRotation = 0f;
        private float currentZRotation = 210f; // Orta değerden başla
        
        private IEnumerator Start()
        {
            // Başlangıç rotasyonunu ayarla
            ApplyRotation();
            
            powerSlider.value = (shootSpeed - shootSpeedMin) / (shootSpeedMax - shootSpeedMin);

            yield return new WaitForSeconds(0.5f);
            LoadCannon();
        }
        
        private void Update()
        {
            HandleMouseInput();
            
            if (isDragging)
            {
                UpdateRotation();
            }


            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Shoot();
            }
        }
        
        private void HandleMouseInput()
        {
            if (GameManager.GameState != GameState.Combat) return;
            
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                StartDragging();
            }
            else if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                StopDragging();
            }

            if (Mouse.current.scroll.ReadValue().y > 0)
            {
                shootSpeed += 5;
                shootSpeed = Mathf.Clamp(shootSpeed, shootSpeedMin, shootSpeedMax);
                powerSlider.value = (shootSpeed - shootSpeedMin) / (shootSpeedMax - shootSpeedMin);
            }else if (Mouse.current.scroll.ReadValue().y < 0)
            {
                shootSpeed -= 5;
                shootSpeed = Mathf.Clamp(shootSpeed, shootSpeedMin, shootSpeedMax);
                powerSlider.value = (shootSpeed - shootSpeedMin) / (shootSpeedMax - shootSpeedMin);
            }
        }
        
        private void StartDragging()
        {
            isDragging = true;
            lastMousePosition = Mouse.current.position.ReadValue();
        }
        
        private void StopDragging()
        {
            isDragging = false;
        }
        
        private void UpdateRotation()
        {
            Vector3 currentMousePosition = Mouse.current.position.ReadValue();
            Vector3 mouseDelta = currentMousePosition - lastMousePosition;
            
            // Mouse X hareketi (sağ-sol) Y rotasyonunu etkiler
            float yRotationDelta = -mouseDelta.x * rotationSpeed * Time.deltaTime;
            currentYRotation += yRotationDelta;
            currentYRotation = Mathf.Clamp(currentYRotation, minYRotation, maxYRotation);
            
            // Mouse Y hareketi (yukarı-aşağı) Z rotasyonunu etkiler
            // Ters işaret kullanıyoruz çünkü mouse yukarı = pozitif Y, ama rotasyon için aşağı = daha büyük açı
            float zRotationDelta = -mouseDelta.y * rotationSpeed * Time.deltaTime;
            currentZRotation += zRotationDelta;
            currentZRotation = Mathf.Clamp(currentZRotation, minZRotation, maxZRotation);
            
            ApplyRotation();
            
            lastMousePosition = currentMousePosition;
        }
        
        private void ApplyRotation()
        {
            // Smooth rotation uygulaması
            Quaternion targetRotation = Quaternion.Euler(0f, currentYRotation, currentZRotation);
            cannon.rotation = Quaternion.Lerp(cannon.rotation, targetRotation, smoothSpeed * Time.deltaTime);
        }

        private void LoadCannon()
        {
            diceToShoot = DiceManager.Instance.GetNextDice();
            if (diceToShoot == null) return;
            diceToShoot.SetState(DiceState.Loaded);
            diceToShoot.transform.position = loadedPoint.position;
        }

        private void Shoot()
        {
            if (diceToShoot == null)
            {
                //TODO: Can't shoot feedback?
                LoadCannon();
                if (diceToShoot == null)
                    return;
            }
            diceToShoot.transform.position = spawnPoint.position;
            
            var direction = spawnPoint.up;
            var velocity = direction * shootSpeed;
            
            Vector3 torque = (Vector3.Cross(velocity.normalized, Vector3.up) * 2) + new Vector3(
                Random.Range(-45f, 45f),
                Random.Range(-45f, 45f),
                Random.Range(-45f, 45f)
            );

            diceToShoot.ShootDice(velocity, torque);
            shootFeedback?.PlayFeedbacks();

            LoadCannon();
        }
        
        private void OnDrawGizmos()
        {
            if (!showGizmos) return;
            
            Gizmos.color = gizmoColor;
            
            // Cannon'un baktığı yönü göster
            Vector3 direction = transform.forward * gizmoLength;
            Gizmos.DrawRay(transform.position, direction);
            
            // Ok başı çiz
            Vector3 arrowEnd = transform.position + direction;
            Vector3 arrowRight = transform.right * 0.5f;
            Vector3 arrowUp = transform.up * 0.5f;
            
            Gizmos.DrawLine(arrowEnd, arrowEnd - direction * 0.2f + arrowRight);
            Gizmos.DrawLine(arrowEnd, arrowEnd - direction * 0.2f - arrowRight);
            Gizmos.DrawLine(arrowEnd, arrowEnd - direction * 0.2f + arrowUp);
            Gizmos.DrawLine(arrowEnd, arrowEnd - direction * 0.2f - arrowUp);
            
            // Rotasyon limitlerini göster (sadece editor'de)
            #if UNITY_EDITOR
            if (Application.isPlaying && isDragging)
            {
                Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
                
                // Y rotasyon aralığını göster
                Quaternion minY = Quaternion.Euler(0, minYRotation, currentZRotation);
                Quaternion maxY = Quaternion.Euler(0, maxYRotation, currentZRotation);
                Gizmos.DrawRay(transform.position, minY * Vector3.forward * gizmoLength * 0.8f);
                Gizmos.DrawRay(transform.position, maxY * Vector3.forward * gizmoLength * 0.8f);
                
                // Z rotasyon aralığını göster
                Quaternion minZ = Quaternion.Euler(0, currentYRotation, minZRotation);
                Quaternion maxZ = Quaternion.Euler(0, currentYRotation, maxZRotation);
                Gizmos.DrawRay(transform.position, minZ * Vector3.forward * gizmoLength * 0.8f);
                Gizmos.DrawRay(transform.position, maxZ * Vector3.forward * gizmoLength * 0.8f);
            }
            #endif
        }
    }
}