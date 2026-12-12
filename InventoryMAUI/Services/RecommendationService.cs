using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryMAUI.Services
{
    internal class RecommendationService
    {
        private readonly MlEngine _mlEngine;
        private readonly AppState _appState;

        public RecommendationService(MlEngine mlEngine, AppState appState)
        {
            _mlEngine = mlEngine;
            _appState = appState;
        }

        public async Task<MlEngine.TrainingResult> GenerateRecommendationsAsync()
        {
            if (!_appState.InventoryLots.Any())
                throw new Exception("No hay datos de inventario cargados");

            var result = MlEngine.TrainingResult.Failed;

            // Ejecutar directamente en lugar de Task.Run para depuración y evitar problemas de threading
            // con AppState o contextos.
            try
            {
                result = _mlEngine.TrainModel(_appState.InventoryLots);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RecommendationService] Error en TrainModel: {ex.Message}");
            }
            
            _appState.SetRecommendations(_mlEngine.GetRecommendations(_appState.InventoryLots));
            return result;
        }

    }
}
