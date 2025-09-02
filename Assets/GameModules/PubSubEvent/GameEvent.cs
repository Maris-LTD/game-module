namespace HoleBox.Systems.Events
{
    using UnityEngine;

    public struct StartGameEvent
    {
        public bool FromLoading;
        public StartGameEvent(bool fromLoading)
        {
            FromLoading = fromLoading;
        }
    }

    public struct ReturnHomeEvent
    {
        public bool FromLoading;   
        public ReturnHomeEvent(bool fromLoading)
        {
            FromLoading = fromLoading;
        }
    }

    public struct CameraSizeSetCompletedEvent
    {
        public float MapWidth           { get; }
        public float MapHeight          { get; }
        public float StaticQueueCount   { get; }
        public float RealCameraSize     { get; }
        public float StandardCameraSize { get; }
        public float QueueRatio         { get; }
        public float StaticRatio        { get; }

        public CameraSizeSetCompletedEvent(float mapWidth, float mapHeight, float realCameraSize, float staticQueueCount, float standardCameraSize, float queueRatio, float staticRatio)
        {
            RealCameraSize     = realCameraSize;
            StandardCameraSize = standardCameraSize;
            MapWidth           = mapWidth;
            MapHeight          = mapHeight;
            StaticQueueCount   = staticQueueCount;
            QueueRatio         = queueRatio;
            StaticRatio        = staticRatio;
        }
    }

    public struct AddBoosterNumberEvent
    {
        public int BoosterId { get; }
        public int Amount    { get; }

        public AddBoosterNumberEvent(int boosterId, int amount)
        {
            BoosterId = boosterId;
            Amount    = amount;
        }
    }

    public struct UseBoosterEvent
    {
        public int BoosterId { get; }

        public UseBoosterEvent(int boosterId) { BoosterId = boosterId; }
    }

    public struct AddExtraSlotEvent
    {
    }

    public struct UseRainbowHoleEvent
    {
    }

    public struct UseUfoBoosterEvent
    {
    }

    public struct CompleteBoosterEvent
    {
        public bool IsSuccess { get; }

        public CompleteBoosterEvent(bool isSuccess) { IsSuccess = isSuccess; }
    }

    public struct SelectStickManEvent
    {
        public Vector2Int Position { get; }
        public SelectStickManEvent(Vector2Int position) { Position = position; }
    }
}