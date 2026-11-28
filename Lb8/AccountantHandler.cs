using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lb8
{
    public class AccountantHandler : Handler
    {
        public override void Handle(Document doc, Action<string> log)
        {
            log("Accounting: checking financial details...");

            if (doc.Amount < 10000)
            {
                log("Accounting approved the document.");
            }
            else
            {
                log("Accounting forwarded document to Director.");
                nextHandler?.Handle(doc, log);
            }
        }
    }
}
