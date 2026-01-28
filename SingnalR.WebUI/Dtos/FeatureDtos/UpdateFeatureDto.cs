using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingnalR.WebUI.Dtos.FeatureDtos
{
	public class UpdateFeatureDto
    {
        public int FeatureId { get; set; }
        public string FeatureText1 { get; set; }
        public string FeatureText2 { get; set; }
        public string FeatureText3 { get; set; }
        public string FeatureTitle1 { get; set; }
        public string FeatureTitle2 { get; set; }
        public string FeatureTitle3 { get; set; }
    }
}
