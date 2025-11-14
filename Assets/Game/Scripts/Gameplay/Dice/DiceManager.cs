using System;
using System.Collections.Generic;
using Game.Scripts.Data;
using TeamCrackin.Utils;
using UnityEngine;

namespace Game.Scripts.Gameplay
{
    public class DiceManager : Singleton<DiceManager>
    {
        [SerializeField] private int positionCount;
        [SerializeField] private float spaceBetweenDice;
        [SerializeField] private List<Transform> openPositionsTransform = new();
        [SerializeField] private Transform diceParent;
        [SerializeField] private DiceController3D dicePrefab;
        private List<Vector3> openPositions = new();
        private List<Vector3> occupiedPositions = new();
        private Dictionary<DiceController3D, Vector3> idlePositionDict = new();
        private List<DiceController3D> allTheDices = new();

        public bool timedDices = false;
        public float diceTime = 7f;
        

        private Camera cam;

        protected override void Awake()
        {
            base.Awake();
            cam = Camera.main;
            FillOpenPositions();
        }

        public void RegisterDice(DiceController3D diceController)
        {
            var assignedPos = openPositions[0];
            idlePositionDict.Add(diceController, assignedPos);
            openPositions.Remove(assignedPos);
            occupiedPositions.Add(assignedPos);
            allTheDices.Add(diceController);
        } 
        
        private void UnregisterDice(DiceController3D diceController)
        {
            Vector3 assignedPos; 

            if (idlePositionDict.Remove(diceController, out assignedPos))
            {
                Vector3 biggerPos = Vector3.one * -100;
                Vector3 biggerPosIndex = Vector3.one * -100;
                for (int i = 0; i < openPositions.Count; i++)
                {
                    var testPos = openPositions[i];

                    if (testPos.x < assignedPos.x) continue;
                    openPositions.Insert(i, assignedPos);
                }
                occupiedPositions.Remove(assignedPos);
            }
        }

        public Vector3 GetDicePosition(DiceController3D diceController)
        {
            if (idlePositionDict.TryGetValue(diceController, out Vector3 myPos))
            {
                return myPos;
            }
            return Vector3.one * -100; 
        }

        public DiceController3D GetNextDice()
        {
            foreach (var dice in allTheDices)
            {
                if (dice.DiceState == DiceState.Idle) return dice;
            }

            return null;
        }
        
        private void FillOpenPositions()
        {
            foreach (var transform in openPositionsTransform)
            {
                openPositions.Add(transform.position);
            }
        }

        public void CreateNewDice(List<Entity> entities)
        {
            var newDice = Instantiate(dicePrefab, openPositions[0], Quaternion.identity);
            newDice.transform.SetParent(diceParent);
            newDice.SetEntities(entities);
        }
    }
}