using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lb8
{
    public abstract class Handler
    {
        protected Handler nextHandler;

        /// <summary>Задає наступну ланку і повертає її, щоб ланцюжок можна було будувати підряд.</summary>
        public Handler SetNext(Handler handler)
        {
            nextHandler = handler;
            return handler;
        }

        public abstract void Handle(Document doc, Action<string> log);
    }
}
