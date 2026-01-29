namespace Game.Gameplay.GrillBoard.Mechanic
{
    using System.Collections.Generic;
    using UnityEngine;

    public class ConveyorView : ABaseGrillBoardView
    {
        [SerializeField] private float      _speed = 1f;
        [SerializeField] private GameObject _slotPrefab;

        private bool    _isRow;
        private float   _step;
        private Vector3 _direction;
        private float   _boundary;
        private bool    _isInitialized;

        private const float SlotWidth = 1f;
        private const float SlotHeight = 1.5f;

        public void SpawnSlots(int amount, bool isRow)
        {
            var slotList = new List<Transform>();
            for (int i = 0; i < amount; i++)
            {
                var slot = GameManagerLucNN.ins.Rent(_slotPrefab, transform).transform;
                slot.localPosition = GetInitialSlotPosition(i, amount, isRow);
                slotList.Add(slot);
            }

            _slots   = slotList.ToArray();
            _maxSlots = _slots.Length;
        }

        public void Initialize(bool isRow)
        {
            _isRow = isRow;
            if (_isRow)
            {
                _direction = Vector3.left;
                _step      = _slots.Length * SlotWidth;
                _boundary  = - (_slots.Length % 2 != 0 ? (_slots.Length / 2f - 0.5f) * SlotWidth : (_slots.Length / 2f) * SlotWidth);
            }
            else
            {
                _direction = Vector3.down;
                _step      = _slots.Length * SlotHeight;
                _boundary  = -(_slots.Length / 2f + 0.5f) * SlotHeight;
            }

            _isInitialized = true;
        }
        
        private Vector3 GetInitialSlotPosition(int index, int totalAmount, bool isRow)
        {
            if (isRow)
            {
                return new Vector3(index * SlotWidth - (totalAmount - 1) * SlotWidth, 0, 0);
            }
            else
            {
                return new Vector3(0, -(index * SlotHeight - (totalAmount - 1) * SlotHeight / 2f), 0);
            }
        }


        private void Update()
        {
            if (!_isInitialized || _slots == null) return;
            foreach (var slot in _slots)
            {
                slot.localPosition += _direction * (_speed * Time.deltaTime);

                if (_isRow)
                {
                    if (slot.localPosition.x < _boundary)
                    {
                        slot.localPosition += new Vector3(_step, 0, 0);
                    }
                }
                else
                {
                    if (slot.localPosition.y < _boundary)
                    {
                        slot.localPosition += new Vector3(0, _step, 0);
                    }
                }
            }
        }

        public override void Reset()
        {
            base.Reset();
            _isInitialized = false;
            if (_slots != null)
            {
                foreach (var slot in _slots)
                {
                    if (slot && slot.gameObject)
                    {
                        slot.SetParent(null);
                        try
                        {
                            GameManagerLucNN.ins.Return(slot.gameObject);
                        }
                        catch (System.Exception)
                        {
                        }
                    }
                }
            }
            _slots = null;
        }
    }
}