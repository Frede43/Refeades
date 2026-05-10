<%@ Page Title="" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="contactus.aspx.cs" Inherits="Website.contactus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <!-- Header Start -->
<div class="container-fluid bg-breadcrumb" runat="server" id="sectcontact" style="background-image: url('images/1.gif'); background-size: cover; background-position: center;">
    <div class="container text-center py-5" style="max-width: 900px;">
        <h1 class="display-4 text-white mb-3 wow fadeInDown" data-wow-delay="0.1s">Get in touch with us</h1>
        <ol class="breadcrumb justify-content-center mb-0 wow fadeInDown" data-wow-delay="0.3s">
            <li class="breadcrumb-item"><a href="home.aspx">Home</a></li>
            <li class="breadcrumb-item active text-white">Contact</li>
        </ol>
    </div>
</div>
<!-- Header End -->

<!-- Contact Start -->
<div class="container-fluid contact-section bg-light py-5">
    <div class="container py-5">
        <!-- Titre principal -->
        <div class="text-center mx-auto pb-5 wow fadeInUp" data-wow-delay="0.2s" style="max-width: 800px;">
            <h5 class="text-primary">Contact Us</h5>
            <h2 class="fw-bold mb-4">A question? A partnership? Write to us directly.</h2>
            <p class="text-muted">Our team will respond to you as soon as possible.</p>
        </div>

        <div class="row g-5 align-items-center">
            <!-- Image de contact -->
            <div class="col-lg-5 wow fadeInLeft" data-wow-delay="0.2s">
                <div class="contact-img position-relative">
                    <img src="images/1.gif" runat="server" id="txtcontaxt" class="img-fluid rounded-4 shadow" alt="Contact">
                </div>
            </div>

            <!-- Formulaire -->
            <div class="col-lg-7 wow fadeInRight" data-wow-delay="0.4s">
                <div class="contact-form p-4 rounded-4 shadow-sm bg-white">
                    <h4 class="text-primary mb-3">Send us a message</h4>
                    <p class="text-muted mb-4">Please fill out the form below carefully.</p>

                    <div class="row g-3">
                        <div class="col-md-6">
                            <div class="form-floating">
                                <input type="text" class="form-control" id="txt_nm" runat="server" placeholder="Your name">
                                <label for="txt_nm">Full Name *</label>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-floating">
                                <input type="email" class="form-control" id="txt_email" runat="server" placeholder="Your email">
                                <label for="txt_email">Email Address *</label>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-floating">
                                <input type="text" class="form-control" id="txtphon" runat="server" placeholder="Phone">
                                <label for="txtphon">Phone</label>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-floating">
                                <input type="text" class="form-control" id="message" runat="server" placeholder="Subject">
                                <label for="message">Subject *</label>
                            </div>
                        </div>
                        <div class="col-12">
                            <div class="form-floating">
                                <textarea class="form-control" placeholder="Your message" runat="server" id="txt_message" style="height: 150px"></textarea>
                                <label for="txt_message">Message *</label>
                            </div>
                        </div>
                        <div class="col-12">
                            <button class="btn btn-primary w-100 py-3 rounded-pill" runat="server" id="btnenreg" onserverclick="btnenreg_ServerClick">Send Message</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Coordonnées -->
        <div class="row text-center g-4 mt-5">
            <div class="col-md-6 col-lg-3 wow fadeInUp" data-wow-delay="0.2s">
                <div class="contact-item p-4 bg-white rounded-4 shadow-sm">
                    <i class="fas fa-map-marker-alt fa-2x text-primary mb-3"></i>
                    <h5>Address</h5>
                    <p class="mb-0" runat="server" id="txtadresse">Avenue of the R.D. Congo, Rohero, Bujumbura</p>
                </div>
            </div>

            <div class="col-md-6 col-lg-3 wow fadeInUp" data-wow-delay="0.3s">
                <div class="contact-item p-4 bg-white rounded-4 shadow-sm">
                    <i class="fas fa-envelope fa-2x text-primary mb-3"></i>
                    <h5>Email</h5>
                    <p class="mb-0" runat="server" id="txtemail">info@gmail.com</p>
                </div>
            </div>

            <div class="col-md-6 col-lg-3 wow fadeInUp" data-wow-delay="0.4s">
                <div class="contact-item p-4 bg-white rounded-4 shadow-sm">
                    <i class="fa fa-phone-alt fa-2x text-primary mb-3"></i>
                    <h5>Phone</h5>
                    <a class="mb-0" runat="server" id="txtphone">(+257) 22 226 916</a>
                </div>
            </div>

            <div class="col-md-6 col-lg-3 wow fadeInUp" data-wow-delay="0.5s">
                <div class="contact-item p-4 bg-white rounded-4 shadow-sm">
                    <i class="fab fa-share-alt fa-2x text-primary mb-3"></i>
                    <h5>Social Networks</h5>
                    <div class="d-flex justify-content-center gap-3 mt-2">
                        <a href="#" runat="server" id="txtfacbkaccount" target="_blank" class="text-primary"><i class="fab fa-facebook-f"></i></a>
                        <a href="#" runat="server" id="txttwitteraccount" target="_blank" class="text-primary"><i class="fab fa-twitter"></i></a>
                        <a href="#" runat="server" id="txtlinkedinaccount" target="_blank" class="text-primary"><i class="fab fa-linkedin-in"></i></a>
                    </div>
                </div>
            </div>
        </div>

        <!-- Carte -->
<div class="mt-5 wow fadeInUp" data-wow-delay="0.2s">
    <iframe 
        class="rounded-4 shadow w-100"
        style="height: 400px; border: none;"
        src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d22856.039848028337!2d29.129751236644083!3d-3.546493887379116!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x19c1960fff4bd1b9%3A0xe9f13b6ce9c30cf7!2sMakabola%2C%20R%C3%A9publique%20d%C3%A9mocratique%20du%20Congo!5e1!3m2!1sfr!2sbi!4v1776514791150!5m2!1sfr!2sbi"
        loading="lazy"
        referrerpolicy="no-referrer-when-downgrade"
        allowfullscreen>
    </iframe>
</div>
    </div>
</div>
<!-- Contact End -->

<style>
    :root {
        --primary-color: #50B280;
    }

    .text-primary {
        color: var(--primary-color) !important;
    }

    .btn-primary {
        background-color: var(--primary-color);
        border: none;
        transition: 0.3s;
    }

    .btn-primary:hover {
        background-color: #3f906a;
    }

    .contact-section .form-control {
        border: 1px solid #ddd;
        border-radius: 10px;
    }

    .contact-section .form-control:focus {
        border-color: var(--primary-color);
        box-shadow: 0 0 0 0.1rem rgba(80, 178, 128, 0.25);
    }

    .contact-item i {
        color: var(--primary-color);
    }

    .contact-item h5 {
        font-weight: 600;
    }

    .contact-item {
        transition: all 0.3s ease;
    }

    .contact-item:hover {
        transform: translateY(-5px);
        box-shadow: 0 8px 16px rgba(0, 0, 0, 0.1);
    }

    .bg-breadcrumb {
        background-color: rgba(0, 0, 0, 0.5);
        background-blend-mode: overlay;
        background-size: cover;
    }
</style>

</asp:Content>
