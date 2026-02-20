using System;
using Unity;

namespace SolidPrinciples
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IUnityContainer _container = new UnityContainer();
            _container.RegisterType<IMessageReader, ConsoleMessageReader>();
            _container.RegisterType<IMessageWriter, ConsoleMessageWriter>();
            
            var app = _container.Resolve<App>();
            app.Run();
        }
    }
};

