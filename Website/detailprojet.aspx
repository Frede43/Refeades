<%@ Page Title="" Language="C#" ValidateRequest="false" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="detailprojet.aspx.cs" Inherits="Website.detailprojet" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!-- Header Start -->
        <div class="container-fluid bg-breadcrumb" runat="server" id="sectblogdetail" style="background-image: url('images/1.gif');">
            <div class="container text-center py-5" style="max-width: 900px;" >
                <h4 class="text-white display-4 mb-4 wow fadeInDown" data-wow-delay="0.1s" runat="server" id="txttitle">Diplomatic Project</h4>
                <ol class="breadcrumb d-flex justify-content-center mb-0 wow fadeInDown" data-wow-delay="0.3s">
                    <li class="breadcrumb-item"><a href="home.aspx">Informations</a></li>
                    <li class="breadcrumb-item"><a href="#">Projets </a></li>
                </ol>    
            </div>
        </div>
        <!-- Header End -->
  <!-- Detail Projet Start -->
   <!-- Project Detail Start -->
<div class="container-fluid py-5 wow fadeInUp" data-wow-delay="0.1s" style="background-color: #f8f9fa;">
    <div class="container py-5">
        <div class="row g-5 align-items-center">
            <!-- Texte du projet -->
            <div class="col-lg-7">
                <div class="section-title position-relative pb-3 mb-4">
                    <h1 class="mb-0" runat="server" id="txttitle2" style="color:#50B280;">
                       
                    </h1>
                </div>
                <p runat="server" id="txtresume" style="font-size:1rem; line-height:1.7; color:#333;">
                   
                </p>
            </div>

            <!-- Image du projet -->
            <div class="col-lg-5 text-center">
                <img class="img-fluid rounded shadow-sm" src="images/9.jpeg" alt="Projet" runat="server" id="img" 
                     style="width:100%; max-height:400px; object-fit:cover;">
            </div>
        </div>

        <!-- Ligne de séparation colorée -->
        <div class="mt-4 mb-5" style="height:4px; width:60px; background-color:#50B280;"></div>
    </div>
</div>
<!-- Project Detail End -->

   <!-- Social Share Start -->
<div class="container my-4">
    <div class="d-flex flex-wrap justify-content-center align-items-center gap-2">
        <span class="me-2">Share this project:</span>

        <!-- Facebook -->
        <a runat="server" ID="shareFacebook" target="_blank" CssClass="btn btn-primary btn-sm">
            <i class="fab fa-facebook-f"></i> Facebook
        </a>

        <!-- Twitter -->
        <a runat="server" ID="shareTwitter" target="_blank" CssClass="btn btn-info btn-sm">
            <i class="fab fa-twitter"></i> Twitter
        </a>

        <!-- LinkedIn -->
        <a runat="server" ID="shareLinkedIn" target="_blank" CssClass="btn btn-sm" style="background-color:#0077b5; color:white;">
            <i class="fab fa-linkedin-in"></i> LinkedIn
        </a>

        <!-- WhatsApp -->
        <a runat="server" ID="shareWhatsApp" target="_blank" CssClass="btn btn-success btn-sm">
            <i class="fab fa-whatsapp"></i> WhatsApp
        </a>

        <!-- Email -->
        <a runat="server" ID="shareEmail" CssClass="btn btn-secondary btn-sm">
            <i class="fa fa-envelope"></i> Email
        </a>
    </div>
</div>
<!-- Social Share End -->


    <!-- Quote End -->
           <!-- Project Start -->
    <div class="container-fluid service py-5">
        <div class="container py-5">
            <div class="text-center mx-auto pb-5 wow fadeInUp" data-wow-delay="0.2s" style="max-width: 800px;">
               
                <h1 class="display-8 mb-4">Activities Related to This Project</h1>
                 <div class="container-sm d-flex mb-4" style="max-width: 100%;">
      <div class="flex-fill p-1" style="background-color: black;"></div>

      <div class="flex-fill p-1" style="background-color: black;"></div>

      <div class="flex-fill p-1" style="background-color: wheat;"></div>
  </div>
            </div>
            <div class="row g-4 justify-content-center">
         <asp:ListView ID="listproje" runat="server">
    <ItemTemplate>
        <div class="col-md-6 col-lg-6 col-xl-3 wow fadeInUp" data-wow-delay="0.2s">
            <div class="service-item shadow-sm rounded overflow-hidden bg-light">
                
                <div class="service-img position-relative" 
                     style="width:100%; height:250px; overflow:hidden; border-bottom:4px solid #008374;">
                    <img src='<%# string.Concat("../files/proje/", Eval("video")) %>' 
                         alt="Image du projet"
                         class="img-fluid w-100 h-100" 
                         style="object-fit:cover;">
                </div>

                <div class="service-content p-4 text-center">
                    <div class="service-content-inner">
                        <a href="#" class="d-inline-block h5 mb-3" style="color:#008374; text-decoration:none;">
                            <%# Eval("titre") %>
                        </a>
                    </div>
                </div>

            </div>
        </div>
    </ItemTemplate>
</asp:ListView>

            </div>
        </div>
    </div>
    <!-- Project End -->
       
    <!-- Projets en cours Start -->
    <div class="container-fluid service pt-6 pb-6">
        <div class="container">
            <div class="text-center mx-auto wow fadeInUp" data-wow-delay="0.1s" style="max-width: 600px;">
                <h1 class="display-6 text-uppercase mb-5">Our Ongoing Projects</h1>
            </div>
            <div class="row g-4">
                <asp:ListView ID="listprojeencour" runat="server" OnItemCommand="lsitprojetacti_ItemCommand">
                    <ItemTemplate>
                        <div class="col-lg-4 col-md-6 wow fadeInUp" data-wow-delay="0.1s">
                            <div class="service-item">
                                <div class="service-inner pb-5">
                                    <img class="img-fluid w-100 img-fixed"  src='<%# string.Concat("../files/proje/", Eval("Img")) %>'
                                        alt="Projet">
                                    <div class="service-text px-5 pt-4">
                                        <h5 class="text-uppercase titre-fixe"><%# Eval("NMCAT") %></h5>
                                        </h4>
                                       
                                    </div>
                                    <asp:LinkButton runat="server" CommandName="viewprojeacti" CommandArgument='<%# Eval("name") %>'
                                        class="btn btn-light px-3"> Read More<i class="bi bi-chevron-double-right ms-1"></i>
                                    </asp:LinkButton>


                                </div>
                            </div>
                        </div>
                    </ItemTemplate>

                    <EmptyDataTemplate>
                        <div class="text-center py-5">
                            <img src="../assets/img/empty.svg" alt="Aucun projet" width="100" class="mb-3" />
                            <h5 class="text-muted">Aucun projet disponible pour le moment.</h5>
                        </div>
                    </EmptyDataTemplate>
                </asp:ListView>

            
            </div>
        </div>
    </div>
    <!-- Projets End -->
      <!-- Projet cloture Start -->
  <div class="container-fluid service pt-6 pb-6">
      <div class="container">
          <div class="text-center mx-auto wow fadeInUp" data-wow-delay="0.1s" style="max-width: 600px;">
              <h1 class="display-6 text-uppercase mb-5">Our Completed Projects</h1>
          </div>
          <div class="row g-4">
              <asp:ListView ID="listprojecloture" runat="server" OnItemCommand="lsitprojetacti_ItemCommand">
                  <ItemTemplate>
                      <div class="col-lg-4 col-md-6 wow fadeInUp" data-wow-delay="0.1s">
                          <div class="service-item">
                              <div class="service-inner pb-5">
                                  <img class="img-fluid w-100 img-fixed"  src='<%# string.Concat("../files/proje/", Eval("Img")) %>'
                                      alt="Projet">
                                  <div class="service-text px-5 pt-4">
                                      <h5 class="text-uppercase titre-fixe"><%# Eval("NMCAT") %></h5>
                                      </h4>
                                     
                                  </div>
                                  <asp:LinkButton runat="server" CommandName="viewprojeacti" CommandArgument='<%# Eval("name") %>'
                                      class="btn btn-light px-3"> Lire Plus<i class="bi bi-chevron-double-right ms-1"></i>
                                  </asp:LinkButton>


                              </div>
                          </div>
                      </div>
                  </ItemTemplate>

                  <EmptyDataTemplate>
                      <div class="text-center py-5">
                          <img src="../assets/img/empty.svg" alt="Aucun projet" width="100" class="mb-3" />
                          <h5 class="text-muted">Aucun projet disponible pour le moment.</h5>
                      </div>
                  </EmptyDataTemplate>
              </asp:ListView>

          
          </div>
      </div>
  </div>
  <!-- Service End -->
            <style>
        .blog-item {
            transition: all 0.3s ease;
            background-color: #fff;
        }

            .blog-item:hover {
                transform: translateY(-6px);
                box-shadow: 0 10px 25px rgba(80,178,128,0.25);
            }

        .blog-img {
            height: 250px;
            overflow: hidden;
            position: relative;
        }

        .blog-photo {
            height: 100%;
            width: 100%;
            object-fit: cover; /* ✅ rend toutes les images de même taille */
            transition: transform 0.4s ease;
        }

        .blog-item:hover .blog-photo {
            transform: scale(1.05);
        }

        .blog-category {
            background-color: #50B280;
            font-size: 0.85rem;
            font-weight: 600;
        }

        .blog-content {
            border-top: 3px solid #50B280;
        }
        .img-fixed {
    width: 100%;
    height: 220px;
    object-fit: cover;
    border-top-left-radius: 8px;
    border-top-right-radius: 8px;
}
        .titre-fixe {
    height: 50px;              /* même hauteur pour tous */
    overflow: hidden;          /* cache le surplus */
    display: -webkit-box;
    -webkit-line-clamp: 2;     /* max 2 lignes */
    -webkit-box-orient: vertical;
}
        /* IMAGE MEME TAILLE */
.img-blog {
    height: 220px;
    object-fit: cover;
}

/* TITRE MEME HAUTEUR */
.titre-blog {
    height: 50px;
    overflow: hidden;
    display: -webkit-box;
    -webkit-line-clamp: 2;
    -webkit-box-orient: vertical;
}

/* DESCRIPTION MEME HAUTEUR */
.desc-blog {
    height: 60px;
    overflow: hidden;
}

/* CARTE UNIFORME */
.blog-item {
    height: 100%;
}
/* CARD */
.blog-card {
    border-radius: 12px;
    overflow: hidden;
    background: #fff;
    box-shadow: 0 5px 20px rgba(0,0,0,0.08);
    transition: 0.3s;
}

.blog-card:hover {
    transform: translateY(-8px);
}

/* IMAGE */
.blog-image {
    position: relative;
    height: 220px;
    overflow: hidden;
}

.blog-image img {
    width: 100%;
    height: 100%;
    object-fit: cover;
}

/* OVERLAY */
.overlay {
    position: absolute;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background: linear-gradient(to top, rgba(0,0,0,0.7), transparent);
}

/* BADGE */
.blog-badge {
    position: absolute;
    top: 10px;
    left: 10px;
    display: flex;
    gap: 10px;
}

.blog-badge span {
    background: rgba(0,0,0,0.6);
    color: #fff;
    padding: 5px 10px;
    border-radius: 20px;
    font-size: 12px;
}

/* TITRE SUR IMAGE */
.blog-title {
    position: absolute;
    bottom: 10px;
    left: 15px;
    right: 15px;
    color: #fff;
    font-size: 18px;
    font-weight: bold;
    text-decoration: none;

    display: -webkit-box;
    -webkit-line-clamp: 2;
    -webkit-box-orient: vertical;
    overflow: hidden;
}

/* BODY */
.blog-body {
    padding: 20px;
}

/* AUTHOR */
.author {
    font-size: 13px;
    color: #777;
}

/* DESCRIPTION */
.desc {
    height: 60px;
    overflow: hidden;
    font-size: 14px;
}

/* BUTTON */
.read-more {
    display: inline-block;
    margin-top: 10px;
    color: #008374;
    font-weight: bold;
    text-decoration: none;
}

.read-more:hover {
    text-decoration: underline;
}
/* HERO SECTION */
.hero-section {
    position: relative;
    background-size: cover;
    background-position: center;
    background-attachment: fixed; /* PARALLAX */
    padding: 120px 0;
    min-height: 500px;
}

/* OVERLAY DEGRADE */
.hero-section::before {
    content: "";
    position: absolute;
    inset: 0;
    background: linear-gradient(to right, rgba(0,0,0,0.8), rgba(0,0,0,0.4));
    z-index: 1;
}

/* CONTENU AU-DESSUS */
.hero-content {
    position: relative;
    z-index: 2;
}

/* STAT BOX */
.stat-box {
    background: rgba(255,255,255,0.1);
    padding: 20px;
    text-align: center;
    border-radius: 10px;
    backdrop-filter: blur(5px);
    color: #fff;
    transition: 0.3s;
}

.stat-box:hover {
    background: rgba(255,255,255,0.2);
}

.stat-box h2 {
    font-size: 28px;
    font-weight: bold;
}

/* BOUTONS */
.btn-primary {
    background-color: #008374;
    border: none;
}

.btn-primary:hover {
    background-color: #006d63;
}

.btn-outline-light:hover {
    background-color: white;
    color: black;
}
/* CARD */
.blog-card-v2 {
    background: #fff;
    border-radius: 15px;
    overflow: hidden;
    box-shadow: 0 8px 25px rgba(0,0,0,0.08);
    transition: 0.4s;
}

.blog-card-v2:hover {
    transform: translateY(-10px);
    box-shadow: 0 15px 35px rgba(0,0,0,0.15);
}

/* IMAGE */
.blog-img-v2 {
    position: relative;
    height: 230px;
    overflow: hidden;
}

.blog-img-v2 img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    transition: 0.5s;
}

.blog-card-v2:hover img {
    transform: scale(1.1);
}

/* OVERLAY */
.overlay-v2 {
    position: absolute;
    inset: 0;
    background: linear-gradient(to top, rgba(0,0,0,0.75), rgba(0,0,0,0.1));
}

/* META */
.meta-v2 {
    position: absolute;
    top: 12px;
    left: 12px;
    display: flex;
    gap: 10px;
}

.meta-v2 span {
    background: rgba(0,0,0,0.6);
    color: #fff;
    font-size: 12px;
    padding: 5px 10px;
    border-radius: 20px;
}

/* TITRE SUR IMAGE */
.title-v2 {
    position: absolute;
    bottom: 15px;
    left: 15px;
    right: 15px;
    color: #fff;
    font-size: 18px;
    font-weight: bold;
    text-decoration: none;

    display: -webkit-box;
    -webkit-line-clamp: 2;
    -webkit-box-orient: vertical;
    overflow: hidden;
}

/* BODY */
.blog-body-v2 {
    padding: 18px;
}

/* AUTHOR */
.author-v2 {
    font-size: 13px;
    color: #777;
    margin-bottom: 8px;
}

/* DESCRIPTION */
.desc-v2 {
    font-size: 14px;
    color: #444;
    height: 55px;
    overflow: hidden;
}

/* BUTTON */
.btn-read-v2 {
    display: inline-block;
    margin-top: 10px;
    color: #008374;
    font-weight: bold;
    text-decoration: none;
    transition: 0.3s;
}

.btn-read-v2:hover {
    color: #005f55;
    transform: translateX(5px);
}

    </style>

</asp:Content>
