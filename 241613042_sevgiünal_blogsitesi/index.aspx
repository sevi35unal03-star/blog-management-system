<%@ Page Title="Gürhan Genç - Web Designer" Language="C#" MasterPageFile="~/masteranasayfa.master" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.index" %>

<asp:Content ID="ContentTitle" ContentPlaceHolderID="TitleContent" runat="server">
    Gürhan Genç - Web Designer
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <header>
        <div class="container">
            <div class="row">
                <div class="span12">
                    <div class="logo">
                        <a href="index.aspx"><img src="images/vesikalık.png" width="152px" height="152px"  alt="Avatar" /></a>
                    </div>
                    <div class="logo-text">
                        <asp:Literal ID="ltlAdSoyadUnvan" runat="server"></asp:Literal>
                        <div class="social-icons">
                            <p class="head-contact">
                                <asp:Literal ID="ltlIletisim" runat="server"></asp:Literal>
                            </p>
                            <ul>
                                <li><a href="#" title="Twitter"><img src="<%= ResolveUrl("~/images/t-icon.png") %>" alt="Twitter" /></a></li>
                                <li><a href="#" title="Facebook"><img src="<%= ResolveUrl("~/images/f-icon.png") %>" alt="Facebook" /></a></li>
                                <li><a href="#" title="Skype"><img src="<%= ResolveUrl("~/images/s-icon.png") %>" alt="Skype" /></a></li>
                            </ul>
                            <div class="clearfix"></div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </header>

    <div id="content">
        <div class="nav">
            <div class="container">
                <div class="row">
                    <div class="span12">
                        <div id="sidemenu">
                            <ul id="nav">
                                <li class="first"><a href="#profile-tab">HAKKIMDA</a></li>
                                <li><a href="#resume-tab">BİYOGRAFİ</a></li>
                                <li><a href="#portfolio-tab">ÇALIŞMALARIM</a></li>
                                <li><a href="#contact-tab">BANA ULAŞIN</a></li>      
                                <li>
                                  <a class="nav-link" id="direct-link" href="/Admin/GelenMesajYönetimi.aspx" onclick="window.location.href='/Admin/GelenMesajYönetimi.aspx';">
                                  <i class="fas fa-cog"></i> Yönetim Paneli
                                 </a>
                               </li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div id="profile-tab" class="page tab" data-index="1">
            <div class="main-head">
                <div class="container">
                    <div class="row">
                        <div class="span12">
                            <h1>HAKKIMDA</h1>
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="container">
                <div class="row">
                    <div class="span12">
                        <blockquote>
                            <p>
                                <asp:Literal ID="litHakkimdaBaslik" runat="server"></asp:Literal>
                            </p>
                        </blockquote>
                        
                        <p>
                            <asp:Literal ID="litHakkimdaAciklama" runat="server"></asp:Literal>
                        </p>
                        
                        <div class="divider1">&nbsp;</div>
                        
                    </div>
                    
                    <div class="span12">
                        <h2>Yaptıklarım</h2>

                            <asp:Literal ID="litYapilanIsler" runat="server"></asp:Literal>
                    </div>
                    
                
                    
                    <div class="span12">
                        <div class="divider1">&nbsp;</div>
                    </div>
                    
                    <div class="span12">
                        <h2>Hızlı İletişim</h2>
                    </div>
                    <div class="span3">
                        <div class="contant-info">
                           <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                        </div>
                    </div>
                    <div class="span4">
                        <div class="contant-info">
                         <asp:Literal ID="Literal2" runat="server"></asp:Literal>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div id="resume-tab" class="page tab" data-index="2">
            <div class="main-head">
                <div class="container">
                    <div class="row">
                        <div class="span12">
                            <h1>Biyografim</h1>
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="container">
                <div class="row">
                    <div class="span8">
                        <h2>İş Bilgilerim</h2>
                        <asp:Literal ID="i" runat="server"></asp:Literal> 
                    </div>
                    
                    <div class="span4">
                        <h2>Yeteneklerim</h2>
                        <asp:Literal ID="litYetenekler" runat="server"></asp:Literal>
                    </div>
                    
                    <div class="span12">
                        <div class="divider1">&nbsp;</div>
                    </div>
                    
                    <div class="span12">
                        <h2>Eğitim Bilgilerim</h2>
                               
                    <asp:Literal ID="litEgitimBilgileri" runat="server"></asp:Literal>
                    </div>
             
                </div>
            </div>
        </div>

        <div id="portfolio-tab" class="page tab" data-index="3">
            <div class="main-head">
                <div class="container">
                    <div class="row">
                        <div class="span12">
                            <h1>My Portfolio</h1>
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="container">
                <div class="row">
                
                    <h2>Çalışmalarım</h2>


                    <asp:Literal ID="litPortfolyo" runat="server"></asp:Literal>
                             
                </div>
            </div>
        </div>

        <div id="contact-tab" class="page tab" data-index="5">
            <div class="main-head">
                <div class="container">
                    <div class="row">
                        <div class="span12">
                            <h1>Bana Ulaşın</h1>
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="container">
                <div class="row">
                    <div class="span12">
                        <h2>Mesaj Gönderin</h2>
                        <div class="show-grid row">
                            <div class="span12">
                                <div id="sucessmessage">&nbsp;</div>
                            </div>
                            <form id="contact_form"> 
                                <div class="span6">
                                    <label>İsim</label>
                                    <input type="text" class="span6" id="name" name="name" runat="server">
                                </div>
                                <div class="span6">
                                    <label>Soyisim</label>
                                    <input type="text" class="span6" id="lastname" name="lastname" runat="server">
                                </div>
                                <div class="span6">
                                    <label>E-posta</label>
                                    <input type="text" class="span6" id="email" name="email" runat="server">
                                </div>
                                <div class="span6">
                                    <label>Telefon</label>
                                    <input type="text" class="span6" id="phone" name="phone" runat="server">
                                </div>
                                <div class="span12">
                                    <label>Mesajınız</label>
                                    <textarea class="span12" id="comment" name="comment" runat="server"></textarea>
                                </div>
                                <div class="span12">
                                    <input type="submit" id="btn_Gonder" value="Gönder" class="btn send-btn" runat="server"  onserverclick="btnGonder_Click">
                                </div>
                            </form>
                        </div>
                        </div>
                        
                        <div class="span12">
                            <div class="divider1"></div>
                        </div>
                        
                        <div class="span3">
                            <h3>İletişim Bilgilerim:</h3>
                            <address>
                                <asp:Literal ID="litIletisimBilgileri" runat="server"></asp:Literal>
                            </address>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>
   <!-- <a class="nav-link" href="/Admin/GelenMesajYönetimi.aspx">
    <i class="fas fa-cog"></i> Yönetim Paneli
</a>-->
    <script type='text/javascript' src='js/jquery-1.8.3.min.js'></script>
    <script type='text/javascript' src="js/jquery.easing.1.3.js"></script>
    <script type='text/javascript' src="js/jquery.plugins.min.js"></script>
    <script type='text/javascript' src="js/tab-animation.js"></script>
    <script type='text/javascript' src="js/jquery.hoverex.min.js"></script>
    <script type='text/javascript' src="js/jquery.scrollTo-1.4.3.1-min.js"></script>
    <script type='text/javascript' src="js/jquery.mobilemenu.js"></script>
    <script type='text/javascript' src="js/bootstrap.min.js"></script>
    <script type="text/javascript" src="js/jflickrfeed.min.js"></script>
    <script type='text/javascript' src="js/jquery.prettyPhoto.js"></script>
    <script type="text/javascript" src="twitter/jquery.tweet.js"></script>
    <script type="text/javascript" src="js/jquery.flexslider.js"></script>
    <script type='text/javascript' src="http://maps.google.com/maps/api/js?sensor=true"></script>
    <script type="text/javascript" src="js/jquery.validate.js"></script>
    <script type='text/javascript' src="js/jquery.ui.map.min.js"></script>
    <script type='text/javascript' src="js/custom.js"></script>
    <script type="text/javascript">
        $(window).bind("load", function () {
            $(document).ready(function () {
                $('#ef-loader-overlay').fadeOut(800);
            });
        });


    </script> 

</asp:Content>