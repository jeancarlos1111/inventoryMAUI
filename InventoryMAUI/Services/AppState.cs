using System;
using System.Collections.Generic;

namespace InventoryMAUI.Services
{
    internal class AppState
    {
        public List<InventoryLot> InventoryLots { get; set; } = new();
        public List<ProductRecommendation> Recommendations { get; set; } = new();
        public string? LoadedSourceName { get; set; }
        public DateTime? LoadedAt { get; set; }

        public event Action? OnChange;

        public void SetInventory(List<InventoryLot> lots, string sourceName)
        {
            InventoryLots = lots;
            Recommendations = new();
            LoadedSourceName = sourceName;
            LoadedAt = DateTime.Now;
            NotifyStateChanged();
        }

        public void SetRecommendations(List<ProductRecommendation> recommendations)
        {
            Recommendations = recommendations;
            NotifyStateChanged();
        }

        public void NotifyStateChanged() => OnChange?.Invoke();
    }
}
