<%@ Page Title="" ValidateRequest="false" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="Website.home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <!-- Carousel Start -->

    <!-- Carousel Start -->
    <div class="container-fluid p-0 mb-6 wow fadeIn" data-wow-delay="0.1s">
        <div id="header-carousel" class="carousel slide" data-bs-ride="carousel">
            <div class="carousel-indicators">
                <button type="button" data-bs-target="#header-carousel" data-bs-slide-to="0" class="active"
                    aria-current="true" aria-label="Slide 1">
                    <img class="img-fluid" src="img/carousel-1.jpg" runat="server" id="img_hom" alt="Image">
                </button>
                <button type="button" data-bs-target="#header-carousel" data-bs-slide-to="1" aria-label="Slide 2">
                    <img class="img-fluid" src="img/carousel-2.jpg" runat="server" id="img_hom1" alt="Image">
                </button>
                <button type="button" data-bs-target="#header-carousel" data-bs-slide-to="2" aria-label="Slide 3">
                    <img class="img-fluid" src="img/carousel-3.jpg" runat="server" id="img_hom2" alt="Image">
                </button>
              
            </div>
            <div class="carousel-inner">
                <div class="carousel-item active">
                    <img class="w-100" src="img/carousel-1.jpg" runat="server" id="img_home" alt="Image">
                    <div class="carousel-caption">
                        <h1 class="display-4 text-uppercase text-white mb-4 animated zoomIn" runat="server" id="txt_home">Best Metalcraft Solutions
                        </h1>
                    </div>
                </div>
                <div class="carousel-item">
                    <img class="w-100" src="img/carousel-2.jpg" runat="server" id="img_home1" alt="Image">
                    <div class="carousel-caption">
                        <h1 class="display-4 text-uppercase text-white mb-4 animated zoomIn" runat="server" id="txt_home_1">Best Metalcraft Solutions
                        </h1>
                    </div>
                </div>
                <div class="carousel-item">
                    <img class="w-100" src="img/carousel-3.jpg" runat="server" id="img_home2" alt="Image">
                    <div class="carousel-caption">
                        <h1 class="display-4 text-uppercase text-white mb-4 animated zoomIn" runat="server" id="txt_home_2">Best Metalcraft Solutions
                        </h1>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Carousel End -->

    <!-- ============================= -->
    <!-- About Start -->
    <div class="container-fluid pt-6 pb-6">
        <div class="container">
            <div class="row g-5">
                <div class="col-lg-6 wow fadeIn" data-wow-delay="0.1s">
                    <div class="about-img">
                        <img class="img-fluid w-100" src="img/about.jpg" runat="server" id="imgamb">
                    </div>
                </div>
                <div class="col-lg-6 wow fadeIn" data-wow-delay="0.5s">
                    <h1 class="display-6 text-uppercase mb-4" runat="server" id="txtnmamb">Ultimate Welding and Quality Metal Solutions</h1>
                    <p class="mb-4" runat="server" id="txtprofilamb">
                        Lorem ipsum dolor sit amet, consectetur adipiscing elit. Curabitur tellus augue,
                      iaculis id elit eget, ultrices pulvinar tortor. Quisque vel lorem porttitor, malesuada arcu
                      quis, fringilla risus. Pellentesque eu consequat augue.
                    </p>
                    <div class="row g-5 mb-4">

                        <div class="col-sm-6">
                            <div class="d-flex align-items-center">
                               
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>

    <!-- About End -->
     <!-- Features Start -->
<div class="container-fluid hero-section wow fadeIn" data-wow-delay="0.1s" runat="server" id="sectbackbg">
    
         <div class="container-lg hero-content">
             <div class="row justify-content-center align-items-stretch">
                 <div class="col-lg-10">

                     <h1 class="display-4 text-white text-uppercase mb-5 text-center">
                         Mission & Vision
                     </h1>

                     <p class="text-light mb-5">

                     </p>


                     <!-- STATS -->
                     <div class="row g-4 justify-content-center">
                         <div class="col-lg-5 d-flex">
        <div class="stat-box stat-box-expanded mission-vision-card flex-fill">
            <h2 class="stat-title">Mission</h2>
            <div class="mission-vision-content mt-4" id="P1" runat="server">
                <asp:ListView ID="listmission" runat="server">
                    <LayoutTemplate>
                        <ul class="mission-list">
                            <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                        </ul>
                    </LayoutTemplate>
                    <ItemTemplate>
                        <li>
                            <i class="fa fa-check-square me-2"></i>
                            <span class="mission-text"><%# Eval("NMSERV") %></span>
                        </li>
                    </ItemTemplate>
                    <EmptyDataTemplate>
                        <p class="text-muted">Aucune mission disponible.</p>
                    </EmptyDataTemplate>
                </asp:ListView>
            </div>
        </div>
    </div>
    <div class="col-lg-5 d-flex">
        <div class="stat-box stat-box-expanded mission-vision-card flex-fill">
            <h2 class="stat-title">Vision</h2>
            <div class="mission-vision-content mt-4" runat="server" id="txtvision">

            </div>
        </div>
    </div>
                     </div>

                 </div>
             </div>
         </div>

</div>
 <!-- Features End -->
    <!-- Features Start -->
<%--    <div class="container-fluid pt-6 pb-6">
        <div class="container pt-4">
            <div class="row g-0 feature-row wow fadeIn" data-wow-delay="0.1s">
                <asp:ListView ID="listmission" runat="server">
                    <ItemTemplate>
                        <div class="col-md-6 col-lg-3 wow fadeIn" data-wow-delay="0.3s">
                            <div class="feature-item border h-100">
                                <div class="feature-icon btn-xxl-square bg-primary mb-4 mt-n4">
                                    <i class="fa fa-check-double fa-2x text-white"></i>
                                </div>
                                <div class="p-5 pt-0">
                                    <h6 class="text-uppercase mb-3"><%# Eval("NMSERV") %></h6>

                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:ListView>

            </div>
        </div>
    </div>--%>
    <!-- Features End -->
    <!-- Services Start -->
    <div class="container-fluid bg-light service py-5">
        <div class="container py-5">
            <div class="mx-auto text-center mb-5" style="max-width: 900px;">
                <h5 class="section-title px-3">Areas of Intervention</h5>
                <h1 class="mb-0">Our Areas of Intervention</h1>
            </div>
            <div class="row g-4">
                <div class="col-lg-12">
                    <div class="row g-4">
                        <asp:ListView ID="listdoma" runat="server">

                            <EmptyDataTemplate>
                                <div class="col-12 text-center py-5">
                                    <div class="no-domain">
                                        <i class="bi bi-emoji-frown mb-3"></i>
                                        <h5>No service areas are available at this time.</h5>
                                    </div>
                                </div>
                            </EmptyDataTemplate>

                            <ItemTemplate>
                                <div class="col-6">
                                    <div class="service-content-inner d-flex align-items-center bg-white border border-primary rounded p-4 pe-0">
                                        <div class="service-content text-end">
                                            <h5 class="mb-4"><%# Eval("NMCAT") %></h5>
                                            <p class="mb-0">
                                               <%# Eval("DESCRPITCAT") %>
                                                </p>
                                        </div>
                                        <div class="service-icon p-4">
                                            <i class="fa fa-globe fa-4x text-primary"></i>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>

                        </asp:ListView>

                    </div>
                </div>

            </div>
        </div>
    </div>
    <!-- Services End -->

    <!-- Blog Start -->
    <div class="container-fluid blog py-5">
        <div class="container py-5">
            <div class="mx-auto text-center mb-5" style="max-width: 900px;">
                <h5 class="section-title px-3">Our Recent News</h5>
                <h1 class="mb-4">Stay Connected to Our News</h1>
                
            </div>
            <div class="row g-4 justify-content-center">
                <asp:ListView ID="listblog" runat="server" DataKeyNames="id" OnItemCommand="listv_ItemCommand">
                    <EmptyDataTemplate>
                        <h2 class="mb-4 text-center" style="color: #F26B5F;">No Activity Performed</h2>
                    </EmptyDataTemplate>
              <ItemTemplate>
    <div class="col-lg-4 col-md-6">

        <div class="blog-card-v2">

            <div class="blog-img-v2">

                <img src='<%# string.Concat("../files/blog/",Eval("photo")) %>' alt="blog">

                <div class="overlay-v2"></div>

                <div class="meta-v2">
                    <span><i class="fa fa-calendar"></i> <%# Eval("DatePub", "{0:dd MMM yyyy}") %></span>
                    <span><i class="fa fa-eye"></i> <%# Eval("NombreVues") %></span>
                </div>

                <asp:LinkButton runat="server"
                    CommandName="view"
                    CommandArgument='<%# Eval("name") %>'
                    CssClass="title-v2">
                    <%# Eval("titre") %>
                </asp:LinkButton>

            </div>

            <div class="blog-body-v2">

                <p class="author-v2">
                    Par <b><%# Eval("presentateur") %></b>
                </p>

                <p class="desc-v2">
                    <%# Eval("description") %>
                </p>

                <asp:LinkButton runat="server"
                    CommandName="view"
                    CommandArgument='<%# Eval("name") %>'
                    CssClass="btn-read-v2">
                    Lire l’article →
                </asp:LinkButton>

            </div>

        </div>

    </div>
</ItemTemplate>
                </asp:ListView>

            </div>
        </div>
    </div>
    <!-- Blog End -->


    <!-- Projets en cours Start -->
    <div class="container-fluid service pt-6 pb-6">
        <div class="container">
            <div class="text-center mx-auto wow fadeInUp" data-wow-delay="0.1s" style="max-width: 600px;">
                <h1 class="display-6 text-uppercase mb-5">Our Ongoing Projects</h1>
            </div>
            <div class="row g-4">
                <asp:ListView ID="listproje" runat="server" OnItemCommand="lsitprojetacti_ItemCommand">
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
                            <h5 class="text-muted">No project available at the moment.</h5>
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
                          <h5 class="text-muted">No project available at the moment.</h5>
                      </div>
                  </EmptyDataTemplate>
              </asp:ListView>

          
          </div>
      </div>
  </div>
  <!-- Service End -->
    <style>
        .domain-card {
            background: #fff;
            border-radius: 15px;
            padding: 25px 20px;
            text-align: center;
            transition: all 0.3s ease;
            border-top: 5px solid #50B280;
            box-shadow: 0 4px 15px rgba(0,0,0,0.05);
            height: 100%;
        }

            .domain-card:hover {
                transform: translateY(-5px);
                border-top-color: #F26B5F;
                box-shadow: 0 6px 20px rgba(80,178,128,0.2);
            }

        .domain-img {
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .domain-photo {
            width: 80px;
            height: 80px;
            object-fit: cover;
            border: 3px solid #50B280;
            padding: 4px;
            background: #fff;
        }

        .domain-title {
            color: #50B280;
            font-weight: 700;
            margin-bottom: 10px;
        }

        .domain-desc {
            color: #555;
            font-size: 0.95rem;
            line-height: 1.5;
            min-height: 60px;
        }

        .no-domain {
            background: #f8f9fa;
            border: 2px dashed #50B280;
            border-radius: 15px;
            padding: 40px 20px;
            color: #555;
        }

            .no-domain i {
                font-size: 2.5rem;
                color: #F26B5F;
            }

            .no-domain h5 {
                color: #50B280;
                font-weight: 600;
            }
    </style>
    <!-- Styles -->
    <style>
        /* Mission & Vision list styling */
.mission-vision-content {
    text-align: left;
    padding-right: 6px;
    padding-left: 6px;
    padding-bottom: 8px;
    padding-top: 8px;
    font-size: 1.18rem;
    line-height: 1.5;
}
.mission-list {
    list-style: none;
    padding: 0;
    margin: 0;
}
.mission-list li {
    display: flex;
    align-items: flex-start;
    gap: 0.6rem;
    padding: 6px 0;
    line-height: 1.4;
}
.mission-list li i {
    color: #FFB300; /* icône orange pour plus de contraste */
    min-width: 24px;
    margin-top: 4px;
    font-size: 1.3em;
}
.mission-text {
    color: #fff;
    display: inline-block;
}
/* si le fond change (e.g. sur la page claire), s'assurer d'une bonne lisibilité */
.stat-box { color: #fff; }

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
