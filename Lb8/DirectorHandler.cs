using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lb8
{
    public class DirectorHandler : Handler
    {
        public override void Handle(Document doc, Action<string> log)
        {
            log("Director: final decision...");
            log("Director approved the document.");
        }
    }
}
