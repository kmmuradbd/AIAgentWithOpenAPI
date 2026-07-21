using Microsoft.SemanticKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.Json.Serialization;

namespace HelloWorldSK
{
    public class LightsPlugin
    {
        private readonly List<LightModel> lights = new()
        {
            new LightModel{Id=1,Name="Table_Lamp",IsOn=false },
            new LightModel{Id=1,Name="Porch Light",IsOn=false },
            new LightModel{Id=1,Name="Chandelier",IsOn=true }
        };

        [KernelFunction("get_lights")]
        [Description("Gets a list of light and their current state")]
        public async Task<List<LightModel>> GetLightsAsync()
        {
            return lights;
        }

        public async Task<LightModel?> ChangeStateAsync(int id, bool isOn)
        {
            var light = lights.FirstOrDefault(light => light.Id == id);
            if(light==null)
            {
                return null;
            }

            light.IsOn = isOn;
            return light;
        }
        public class LightModel
        {
            [JsonPropertyName("id")]
            public int Id { get; set; }
            [JsonPropertyName("name")]
            public string Name { get; set; }
            [JsonPropertyName("is_on")]
            public bool? IsOn { get; set; }
        }
    }
}
