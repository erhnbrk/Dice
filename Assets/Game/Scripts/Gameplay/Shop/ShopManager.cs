using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Shop
{
    public class ShopManager : MonoBehaviour
    {
        [SerializeField] private GameObject unfoldedDicePf;
        [SerializeField] private Transform shopParent;
        [SerializeField] private List<Transform> itemPositions = new();
        [SerializeField] private List<Collider> buyButtons = new();
        [SerializeField] private AnimationCurve scaleCurve;
        [SerializeField] private LayerMask buttonLayerMask;
        
        [Header("Feedbacks")]
        [SerializeField] private MMF_Player shrinkFeedback;

        private List<GameObject> instantiatedDices = new();
        private Camera cam;

        private bool canBuy = false;

        private void Start()
        {
            cam = Camera.main;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<GameStateChangedEvent>(GameStateChanged);
        }
        
        private void OnDisable()
        {
            EventBus.Unsubscribe<GameStateChangedEvent>(GameStateChanged);
        }

        private void Update()
        {
            if(GameManager.GameState == GameState.Shop) HandleInput();
        }

        private void HandleInput()
        {
            if (!canBuy) return;
            if (!Mouse.current.leftButton.wasPressedThisFrame) return;
            
            var _mousePos = Mouse.current.position.ReadValue();
            
            Ray _ray = cam.ScreenPointToRay(_mousePos);
            Physics.Raycast(_ray, out var _hit, Mathf.Infinity, buttonLayerMask);

            if (_hit.collider == null) return;
            for (var _i = 0; _i < buyButtons.Count; _i++)
            {
                var _col = buyButtons[_i];
                if (_col == _hit.collider)
                {
                    BuyDice(_i);
                }
            }
        }

        private void BuyDice(int diceIndex)
        {
            var _diceObj = instantiatedDices[diceIndex];
            var _unfoldedDice = _diceObj.GetComponent<UnfoldedDice>();

            _unfoldedDice.FoldTheDice();

            canBuy = false;

            StartCoroutine(ChangeGameState(_unfoldedDice));
        }

        private IEnumerator ChangeGameState(UnfoldedDice unfoldedDice)
        {
            yield return new WaitForSeconds(1.5f);
            // Destroy buttons
            foreach (var _btnCol in buyButtons)
            {
                StartCoroutine(MoveTransform(_btnCol.transform, _btnCol.transform.position + Vector3.down * 3));
                yield return new WaitForSeconds(.1f);
            }
            
            DiceManager.Instance.CreateNewDice(unfoldedDice.GetEntities());
            
            foreach (var _dice in instantiatedDices)
            {
                StartCoroutine(ShrinkTransform(_dice.transform));
                yield return new WaitForSeconds(.1f);
            }
            
            yield return new WaitForSeconds(1f);
            
            GameManager.Instance.SetGameState(GameState.Map);
        }

        private void GameStateChanged(GameStateChangedEvent obj)
        {
            if(GameManager.GameState == GameState.Shop)
            {
                
                canBuy = true;
                for (int _i = instantiatedDices.Count - 1; _i >= 0; _i--)
                {
                    var _dice = instantiatedDices[_i];
                    Destroy(_dice);
                }
                instantiatedDices.Clear();
                
                StartCoroutine(GenerateDices());
                foreach (var _btnCol in buyButtons)
                {
                    StartCoroutine(MoveTransform(_btnCol.transform, _btnCol.transform.position + Vector3.up));
                }
            }
        }

        private IEnumerator MoveTransform(Transform t, Vector3 targetPos)
        {
            var _duration = 0.5f;
            var _timeElapsed = 0f;

            var _startPos = t.position;
            
            
            while (_timeElapsed < _duration)
            {
                t.position = Vector3.Lerp(_startPos, targetPos, _timeElapsed / _duration);
                _timeElapsed += Time.deltaTime;
                yield return null;
            }
        }
        
        private IEnumerator ShrinkTransform(Transform t)
        {
            var _duration = 0.5f;
            var _timeElapsed = 0f;

            var _startScale = t.localScale;
            var _targetScale = Vector3.zero;
            
            
            while (_timeElapsed < _duration)
            {
                t.localScale = Vector3.Lerp(_startScale, _targetScale, _timeElapsed / _duration);
                _timeElapsed += Time.deltaTime;
                yield return null;
            }
            
            shrinkFeedback?.PlayFeedbacks(t.position);
        }

        private IEnumerator GenerateDices()
        {
            for (int _i = 0; _i < itemPositions.Count; _i++)
            {
                var _transform = GenerateRandomDice(_i);
                _transform.localScale = Vector3.zero;
                yield return new WaitForSeconds(.25f);
                StartCoroutine(ScaleTransform(_transform));
            }
        }

        private IEnumerator ScaleTransform(Transform transform)
        {
            var _timeElapsed = 0f;
            var _duration = 0.5f;

            var _startScale = transform.localScale;
            var _targetScale = Vector3.one * .75f;
            
            while (_timeElapsed < _duration)
            {
                var _t = scaleCurve.Evaluate(_timeElapsed / _duration);

                transform.localScale = Vector3.Lerp(_startScale, _targetScale, _t);
                _timeElapsed += Time.deltaTime;
                yield return null;
            }

            transform.localScale = _targetScale;
        }

        private Transform GenerateRandomDice(int posIndex)
        {
            var _diceObj = Instantiate(unfoldedDicePf, itemPositions[posIndex].position, Quaternion.Euler(90, -90, 0));
            instantiatedDices.Add(_diceObj);
            _diceObj.transform.SetParent(shopParent);
            return _diceObj.transform;
        }
    }
}