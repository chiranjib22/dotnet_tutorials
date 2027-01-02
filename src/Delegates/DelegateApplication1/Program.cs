using DelegateApplication1;

WorkPerformHandler workPerformHandler = new WorkPerformHandler(Worker.Worker_WorkPerformed);
WorkCompleteHandler workCompleteHandler = new WorkCompleteHandler(Worker.Worker_WorkCompleted);

Worker worker = new Worker();
worker.DoWork(5,"Generating Report", workPerformHandler, workCompleteHandler);
