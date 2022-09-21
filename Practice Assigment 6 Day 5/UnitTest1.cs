using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using System;








namespace Practice_Assigment_6_Day_5
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {

            IWebDriver driver = new ChromeDriver();

            //        driver.Manage().Window.Maximize();
            //        driver.Navigate().GoToUrl("https://demoqa.com/");

            //        driver.FindElement(By.XPath("//h5[text()='Elements']")).Click();

            //        driver.FindElement(By.XPath("//span[text()='Text Box']")).Click();

            //        driver.FindElement(By.Id("userName")).SendKeys("Ahmad" + Keys.Enter);

            //        driver.FindElement(By.Id("userEmail")).SendKeys("ahmad1@gmail.com" + Keys.Enter);

            //        driver.FindElement(By.Id("currentAddress")).SendKeys("Lahore" + Keys.Enter);

            //        driver.FindElement(By.Id("permanentAddress")).SendKeys("Gujranwala" + Keys.Enter);

            //        driver.FindElement(By.Id("submit")).SendKeys(Keys.Enter);

            driver.Url = "https://fs2.formsite.com/meherpavan/form2/index.html?1537702596407";
            driver.Manage().Window.Maximize();
            Thread.Sleep(4000);
            driver.FindElement(By.Id("RESULT_TextField-1")).SendKeys("Ahmad");
            driver.FindElement(By.Id("RESULT_TextField-2")).SendKeys("Raza");
            driver.FindElement(By.Id("RESULT_TextField-3")).SendKeys("03047489669");
            driver.FindElement(By.Id("RESULT_TextField-4")).SendKeys("Pakistan");
            driver.FindElement(By.Id("RESULT_TextField-5")).SendKeys("Lahore");
            driver.FindElement(By.Id("RESULT_TextField-6")).SendKeys("@gmail.com");
            IWebElement yesRadio = driver.FindElement(By.XPath("//input[@value='Radio-0']"));
            Actions action = new Actions(driver);
            action.MoveToElement(yesRadio).Click().Perform();
            IWebElement yesCheck = driver.FindElement(By.XPath("//input[@value='CheckBox-1']"));
            action.MoveToElement(yesCheck).Click().Perform();
            IWebElement yesCheck1 = driver.FindElement(By.XPath("//input[@value='CheckBox-2']"));
            action.MoveToElement(yesCheck1).Click().Perform();
            IWebElement yesCheck2 = driver.FindElement(By.XPath("//input[@value='CheckBox-3']"));
            action.MoveToElement(yesCheck2).Click().Perform();
            IWebElement yesCheck3 = driver.FindElement(By.XPath("//input[@value='CheckBox-4']"));
            action.MoveToElement(yesCheck3).Click().Perform();
            IWebElement yesCheck4 = driver.FindElement(By.XPath("//input[@value='CheckBox-5']"));
            action.MoveToElement(yesCheck4).Click().Perform();
            driver.FindElement(By.Id("RESULT_RadioButton-9")).Click();
            driver.FindElement(By.XPath("//option[text()='Afternoon']")).Click();
            Thread.Sleep(5000);
            driver.FindElement(By.Id("FSsubmit")).Click();













        }
        //    [TestMethod]
        //    public void TestMethod2()
        //    {
        //        IWebDriver driver = new ChromeDriver();


        //        driver.Manage().Window.Maximize();
        //        driver.Navigate().GoToUrl("https://demoqa.com/");

        //        driver.FindElement(By.XPath("//h5[text()='Elements']")).Click();

        //        driver.FindElement(By.XPath("//span[text()='Check Box']")).Click();

        //        IWebElement a = driver.FindElement(By.CssSelector("#tree-node > ol > li > span > button > svg"));
        //        a.Click();

        //        IWebElement b = driver.FindElement(By.CssSelector("#tree-node > ol > li > ol > li:nth-child(1) > span > button > svg"));
        //        b.Click();

        //        IWebElement c = driver.FindElement(By.XPath(" //span[text()='Commands']"));
        //        c.Click();

        //        IWebElement d = driver.FindElement(By.CssSelector("#tree-node > ol > li > ol > li:nth-child(2) > span > button > svg"));
        //        d.Click();

        //        IWebElement e = driver.FindElement(By.CssSelector("#tree-node > ol > li > ol > li:nth-child(2) > ol > li:nth-child(1) > span > button > svg"));
        //        e.Click();

        //        IWebElement f = driver.FindElement(By.XPath("//span[text()='Angular']"));
        //        f.Click();


        //        IWebElement g = driver.FindElement(By.CssSelector("#tree-node > ol > li > ol > li.rct-node.rct-node-parent.rct-node-collapsed > span > button > svg"));
        //        g.Click();



        //        IWebElement h = driver.FindElement(By.XPath("//span[text()='Word File.doc']"));
        //        h.Click();


        //    }

        //    [TestMethod]
        //    public void Method3()
        //    {
        //        IWebDriver driver = new ChromeDriver();

        //        driver.Manage().Window.Maximize();
        //        driver.Navigate().GoToUrl("https://demoqa.com/");

        //        driver.FindElement(By.XPath("//h5[text()='Elements']")).Click();


        //        driver.FindElement(By.XPath("//span[text()='Radio Button']")).Click();


        //        driver.FindElement(By.XPath("//label[text()='Yes']")).Click();




        //    }

        //    [TestMethod]

        //    public void Method4()
        //    {
        //        IWebDriver driver = new ChromeDriver();

        //        driver.Manage().Window.Maximize();
        //        driver.Navigate().GoToUrl("https://demoqa.com/");

        //        driver.FindElement(By.XPath("//h5[text()='Elements']")).Click();


        //        driver.FindElement(By.XPath("//span[text()='Web Tables']")).Click();


        //        driver.FindElement(By.Id("addNewRecordButton")).Click();

        //        driver.FindElement(By.Id("firstName")).SendKeys("Ahmad" + Keys.Tab);

        //        driver.FindElement(By.Id("lastName")).SendKeys("Raza" + Keys.Tab);

        //        driver.FindElement(By.Id("userEmail")).SendKeys("ahmad1@gmail.com" + Keys.Tab);

        //        IWebElement k = driver.FindElement(By.Id("age"));
        //        k.SendKeys("24" + Keys.Tab);



        //        IWebElement j = driver.FindElement(By.Id("salary"));
        //        j.SendKeys("25000" + Keys.Tab);



        //        driver.FindElement(By.Id("department")).SendKeys("QA Analyist" + Keys.Tab);



        //        driver.FindElement(By.Id("submit")).Click();

        //        edit Form

        //        Thread.Sleep(3000);


        //        IWebElement y = driver.FindElement(By.CssSelector("#edit-record-4 > svg"));
        //        y.Click();

        //        IWebElement k1 = driver.FindElement(By.Id("age"));

        //        k1.Clear();
        //        k1.SendKeys("25");

        //        IWebElement j1 = driver.FindElement(By.Id("salary"));
        //        j1.Clear();
        //        j1.SendKeys("200000");




        //        driver.FindElement(By.Id("submit")).Click();


        //        Thread.Sleep(3000);


        //        driver.FindElement(By.CssSelector("#delete-record-4 > svg")).Click();


        //    }

        //    [TestMethod]
        //    public void method5()
        //    {

        //        IWebDriver driver = new ChromeDriver();

        //        driver.Manage().Window.Maximize();


        //        driver.Navigate().GoToUrl("https://demoqa.com/");

        //        driver.FindElement(By.XPath("//h5[text()='Elements']")).Click();

        //        driver.FindElement(By.XPath("//span[text()='Buttons']")).Click();

        //        Actions actions = new Actions(driver);
        //        IWebElement dbl = driver.FindElement(By.Id("doubleClickBtn"));
        //        actions.DoubleClick(dbl).Perform();
        //        dbl.SendKeys(Keys.Tab);

        //        IWebElement rcl = driver.FindElement(By.Id("rightClickBtn"));
        //        actions.ContextClick(rcl).Perform();

        //        rcl.SendKeys(Keys.Tab);

        //        IWebElement clk = driver.FindElement(By.XPath("//button[text()='Click Me']"));
        //        clk.Click();







        //    }
        //    [TestMethod]
        //    public void Iframes()
        //    {

        //        IWebDriver driver = new ChromeDriver();

        //        driver.Manage().Window.Maximize();


        //        driver.Navigate().GoToUrl("https://demoqa.com/");

        //        string e = "This is a sample page";

        //        driver.FindElement(By.XPath("//span[text()='Frames']")).Click();
        //        driver.SwitchTo().Frame(driver.FindElement(By.Id("frame1")));
        //        string iframeHeading1 = driver.FindElement(By.Id("sampleHeading")).Text;
        //        Console.WriteLine(iframeHeading1);
        //        Assert.AreEqual(e, iframeHeading1);
        //        driver.SwitchTo().DefaultContent();

        //        driver.FindElement(By.TagName("body")).Click();
        //        driver.SwitchTo().Frame(driver.FindElement(By.Id("frame2")));
        //        string iframeHeading2 = driver.FindElement(By.Id("sampleHeading")).Text;
        //        Console.WriteLine(iframeHeading2);
        //        Assert.AreEqual(e, iframeHeading2);
        //        driver.SwitchTo().DefaultContent();

        //        Nested frame

        //      driver.FindElement(By.XPath("//span[text()='Nested Frames']")).Click();
        //        driver.SwitchTo().Frame(driver.FindElement(By.Id("frame1")));
        //        string text1 = driver.FindElement(By.TagName("body")).Text;
        //        MessageBox.Show(text1);

        //        sample code for frame with index


        //          driver.SwitchTo().Frame(0);
        //        string text1 = driver.FindElement(By.TagName("body")).Text;
        //        MessageBox.Show(text1);
        //        driver.SwitchTo().Frame(1);
        //        string text1 = driver.FindElement(By.TagName("body")).Text;
        //        MessageBox.Show(text1);



        //        driver.SwitchTo().Frame(driver.FindElement(By.XPath("//iframe[@srcdoc='<p>Child Iframe</p>']")));
        //        string text2 = driver.FindElement(By.XPath("//p[text()='Child Iframe']")).Text;
        //        MessageBox.Show(text2);
        //        driver.SwitchTo().ParentFrame();
        //        string text3 = driver.FindElement(By.TagName("body")).Text;
        //        MessageBox.Show(text3);
        //        driver.SwitchTo().ParentFrame();
        //        string defaultcontext = driver.FindElement(By.XPath("//div[text()='Nested Frames']")).Text;
        //        MessageBox.Show(defaultcontext);




        //    }

        //    [TestMethod]
        //    public void BrowserWindows()
        //    {
        //        IWebDriver driver = new ChromeDriver();
        //        driver.Url = "https://demoqa.com/";
        //        driver.Manage().Window.Maximize();
        //        IJavaScriptExecutor js = driver as IJavaScriptExecutor;
        //        Thread.Sleep(2000);
        //        js.ExecuteScript("window.scrollBy(0,500);");
        //        Thread.Sleep(2000);
        //        driver.FindElement(By.XPath("//h5[text()='Alerts, Frame & Windows']")).Click();
        //        driver.FindElement(By.XPath("//span[text()='Browser Windows']")).Click();
        //        driver.FindElement(By.Id("tabButton")).Click();
        //        Thread.Sleep(2000);
        //        driver.SwitchTo().Window(driver.WindowHandles[0]);
        //        driver.FindElement(By.Id("windowButton")).Click();
        //        Thread.Sleep(2000);
        //        driver.SwitchTo().Window(driver.WindowHandles[0]);
        //        driver.FindElement(By.Id("messageWindowButton")).Click();
        //        Thread.Sleep(2000);
        //        driver.SwitchTo().Window(driver.WindowHandles[0]);
        //        Thread.Sleep(2000);
        //    }

        //    [TestMethod]
        //    public void ModalDialog()
        //    {
        //        IWebDriver driver = new ChromeDriver();
        //        driver.Url = "https://demoqa.com/";
        //        driver.Manage().Window.Maximize();
        //        IJavaScriptExecutor js = driver as IJavaScriptExecutor;
        //        Thread.Sleep(2000);
        //        js.ExecuteScript("window.scrollBy(0,500);");
        //        Thread.Sleep(2000);
        //        driver.FindElement(By.XPath("//h5[text()='Alerts, Frame & Windows']")).Click();
        //        driver.FindElement(By.XPath("//span[text()='Modal Dialogs']")).Click();
        //        IWebElement smalButton = driver.FindElement(By.XPath("//button[text()='Small modal']"));
        //        smalButton.Click();


        //    }


        //    [TestMethod]
        //    public void Bookstore()
        //    {

        //        IWebDriver driver = new ChromeDriver();
        //        driver.Url = "https://demoqa.com/";
        //        driver.Manage().Window.Maximize();
        //        driver.FindElement(By.XPath("//h5[text()='Book Store Application']")).Click();
        //        driver.FindElement(By.XPath("//span[text()='Login']")).Click();
        //        driver.FindElement(By.Id("newUser")).Click();
        //        driver.FindElement(By.Id("firstname")).SendKeys("Ahmad");
        //        driver.FindElement(By.Id("lastname")).SendKeys("Raza");
        //        driver.FindElement(By.Id("userName")).SendKeys("Ahmad Raza");
        //        driver.FindElement(By.Id("password")).SendKeys("Ahmad1@");
        //        Thread.Sleep(20000);
        //        driver.FindElement(By.XPath("//button[@id='register']")).Click();
        //        Thread.Sleep(5000);
        //        driver.FindElement(By.Id("gotologin")).Click();
        //        Thread.Sleep(2000);
        //        driver.FindElement(By.Id("userName")).SendKeys("Ahmad Raza");
        //        driver.FindElement(By.Id("password")).SendKeys("Ahmad1@");
        //        Thread.Sleep(2000);
        //        driver.FindElement(By.XPath("//button[@id='login']")).Click();
        //        Thread.Sleep(5000);
        //        driver.FindElement(By.Id("gotoStore")).Click();
        //        Thread.Sleep(3000);
        //        IWebElement searchBox = driver.FindElement(By.Id("searchBox"));
        //        searchBox.Click();
        //        searchBox.SendKeys("Git Pocket Guide");
        //        IWebElement searchIcon = driver.FindElement(By.XPath("//span[@id='basic-addon2']"));
        //        searchIcon.Click();
        //        driver.FindElement(By.Id("see-book-Git Pocket Guide")).Click();

        //        Thread.Sleep(2000);

        //        IWebElement backToBookStore = driver.FindElement(By.XPath("//div[@class='text-left fullButton']"));
        //        backToBookStore.Click();
        //        Thread.Sleep(3000); ;

        //    }

        //    [TestMethod]

        //    public void VolunteerSignUp()
        //    {
        //        IWebDriver driver = new ChromeDriver();
        //        driver.Url = "https://fs2.formsite.com/meherpavan/form2/index.html?1537702596407";
        //        driver.Manage().Window.Maximize();
        //        Thread.Sleep(4000);
        //        driver.FindElement(By.Id("RESULT_TextField-1")).SendKeys("Ahmad");
        //        driver.FindElement(By.Id("RESULT_TextField-2")).SendKeys("Raza");
        //        driver.FindElement(By.Id("RESULT_TextField-3")).SendKeys("03047489669");
        //        driver.FindElement(By.Id("RESULT_TextField-4")).SendKeys("Pakistan");
        //        driver.FindElement(By.Id("RESULT_TextField-5")).SendKeys("Lahore");
        //        driver.FindElement(By.Id("RESULT_TextField-6")).SendKeys("@gmail.com");
        //        IWebElement yesRadio = driver.FindElement(By.XPath("//input[@value='Radio-0']"));
        //        Actions action = new Actions(driver);
        //        action.MoveToElement(yesRadio).Click().Perform();
        //        IWebElement yesCheck = driver.FindElement(By.XPath("//input[@value='CheckBox-1']"));
        //        action.MoveToElement(yesCheck).Click().Perform();
        //        IWebElement yesCheck1 = driver.FindElement(By.XPath("//input[@value='CheckBox-2']"));
        //        action.MoveToElement(yesCheck1).Click().Perform();
        //        IWebElement yesCheck2 = driver.FindElement(By.XPath("//input[@value='CheckBox-3']"));
        //        action.MoveToElement(yesCheck2).Click().Perform();
        //        IWebElement yesCheck3 = driver.FindElement(By.XPath("//input[@value='CheckBox-4']"));
        //        action.MoveToElement(yesCheck3).Click().Perform();
        //        IWebElement yesCheck4 = driver.FindElement(By.XPath("//input[@value='CheckBox-5']"));
        //        action.MoveToElement(yesCheck4).Click().Perform();
        //        driver.FindElement(By.Id("RESULT_RadioButton-9")).Click();
        //        driver.FindElement(By.XPath("//option[text()='Afternoon']")).Click();
        //        Thread.Sleep(5000);
        //        driver.FindElement(By.Id("FSsubmit")).Click();
        //    }

        //    [TestMethod]
        //    public void AutomateSelenium()
        //    {
        //        IWebDriver driver = new ChromeDriver();
        //        driver.Url = "https://www.tutorialspoint.com/selenium/selenium_automation_practice.htm";
        //        driver.Manage().Window.Maximize();
        //        IJavaScriptExecutor js = driver as IJavaScriptExecutor;
        //        Thread.Sleep(2000);
        //        js.ExecuteScript("window.scrollBy(0,500);");
        //        Thread.Sleep(2000);
        //        driver.FindElement(By.XPath("//input[@name='firstname']")).SendKeys("Ahmad");
        //        driver.FindElement(By.XPath("//input[@name='lastname']")).SendKeys("Raza");
        //        IWebElement maleRadio = driver.FindElement(By.XPath("//input[@value='Male']"));
        //        Actions action = new Actions(driver);
        //        action.MoveToElement(maleRadio).Click().Perform();
        //        IWebElement yesRadio = driver.FindElement(By.XPath("//input[@value='1']"));
        //        action.MoveToElement(yesRadio).Click().Perform();
        //        driver.FindElement(By.XPath("(//input[@style='width:95%;padding:4px 0px 4px 5px;margin:4px 0px'])[3]")).SendKeys("09 September");
        //        IWebElement automate = driver.FindElement(By.XPath("//input[@value='Automation Tester']"));
        //        action.MoveToElement(automate).Click().Perform();
        //        IWebElement ide = driver.FindElement(By.XPath("//input[@value='Selenium IDE']"));
        //        action.MoveToElement(ide).Click().Perform();
        //        driver.FindElement(By.XPath("(//select[@style='width:95%;padding:4px 0px 4px 5px;margin:4px 0px;outline:1px solid #d6d6d6!important'])[1]")).Click();
        //        driver.FindElement(By.XPath("//option[text()='Asia']")).Click();
        //        Thread.Sleep(4000);
        //        driver.FindElement(By.XPath("//option[text()='WebElement Commands']"));
        //        driver.FindElement(By.XPath("//button[@name='submit']")).Click();
        //    }


        //    [TestMethod]
        //    public void AutomateDemo()
        //    {
        //        IWebDriver driver = new ChromeDriver();
        //        driver.Url = "https://www.techlistic.com/p/selenium-practice-form.html";
        //        driver.Manage().Window.Maximize();
        //        IJavaScriptExecutor js = driver as IJavaScriptExecutor;
        //        Thread.Sleep(2000);
        //        js.ExecuteScript("window.scrollBy(0,200);");
        //        Thread.Sleep(2000);
        //        driver.FindElement(By.XPath("//input[@name='firstname']")).SendKeys("Ahmad");
        //        driver.FindElement(By.XPath("//input[@name='lastname']")).SendKeys("Raza");
        //        driver.FindElement(By.Id("sex-0")).Click();
        //        driver.FindElement(By.Id("exp-0")).Click();
        //        driver.FindElement(By.Id("datepicker")).SendKeys("09 September");
        //        driver.FindElement(By.Id("profession-1")).Click();
        //        driver.FindElement(By.Id("tool-2")).Click();
        //        driver.FindElement(By.Id("continents")).Click();
        //        driver.FindElement(By.XPath("//option[text()='Australia']")).Click();
        //        Thread.Sleep(4000);
        //        driver.FindElement(By.Id("//option[text()='WebElement Commands']")).Click();
        //        driver.FindElement(By.Id("submit")).Click();
        //    }




        }

    }
