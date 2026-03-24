using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using VContainer;
using UnityEngine;

namespace Base
{
// Quản lý state machine generic - Dùng được với bất kỳ enum nào
    [Serializable]
    public class StateMachine<TStateType> where TStateType : Enum
    {
        private readonly IObjectResolver container;
        private readonly Dictionary<Type, IState> stateCache; // Cache state đã tạo để tái sử dụng
        private readonly Dictionary<TStateType, Type> stateTypeMap; // Map enum → Type
        private readonly EqualityComparer<TStateType> enumComparer; // Cache comparer cho IsInState

        private IState currentState;

        public TStateType CurrentStateType { get; set; }

        public StateMachine(IObjectResolver container, Dictionary<TStateType, Type> stateTypeMap)
        {
            this.container = container;
            this.stateTypeMap = stateTypeMap;
            this.stateCache = new Dictionary<Type, IState>(stateTypeMap.Count); // Pre-allocate capacity
            this.enumComparer = EqualityComparer<TStateType>.Default;
        }

        // Chuyển sang state mới
        public async UniTask ChangeState(TStateType stateType, object data = null)
        {
            if (currentState != null)
            {
                await currentState.Exit();
            }

            // Lấy Type từ enum
            if (!stateTypeMap.TryGetValue(stateType, out Type type))
            {
                Debug.LogError($"State type not found: {stateType}");
                return;
            }

            // Get hoặc create state
            if (!stateCache.TryGetValue(type, out IState state))
            {
                state = (IState)container.Resolve(type); // Tạo instance qua VContainer
                stateCache[type] = state;
            }

            currentState = state;
            CurrentStateType = stateType;

            await currentState.Enter(data);
        }

        // Update state hiện tại
        public async UniTask Update()
        {
            if (currentState != null)
            {
                await currentState.Update();
            }
        }

        // Kiểm tra có đang ở state này không
        public bool IsInState(TStateType stateType)
        {
            return enumComparer.Equals(CurrentStateType, stateType); // Dùng cached comparer
        }
    }
}