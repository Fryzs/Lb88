using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lb8
{
    public class ManagerHandler : Handler
    {
        public override void Handle(Document doc, Action<string> log)
        {
            log("Manager: reviewing document...");

            if (doc.Amount < 1000)
            {
                log("Manager approved the document.");
            }
            else
            {
                log("Manager forwarded document to Accounting.");
                nextHandler?.Handle(doc, log);
            }
        }
    }
}
