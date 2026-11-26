using ApplicationOfMultipleInheritance;

HPLaserJetPrinter hPLaserJetPrinter = new HPLaserJetPrinter();

hPLaserJetPrinter.Scan("Scan services by HPLaserJetPrinter");
hPLaserJetPrinter.Print("Print services by HPLaserJetPrinter");
hPLaserJetPrinter.Fax("Fax services by HPLaserJetPrinter");
hPLaserJetPrinter.PrintDuplex("Print Duplex services by HPLaserJetPrinter");

LiquidInkjetPrinter liquidInkjetPrinter = new LiquidInkjetPrinter();
liquidInkjetPrinter.Scan("Scan services by LiquidInkjetPrinter");
liquidInkjetPrinter.Print("Print services by LiquidInkjetPrinter");

