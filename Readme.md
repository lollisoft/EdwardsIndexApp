# First attempted Google AI discussion result

This is a first placeholder about the idea and to place a project name to it.

# The Edwards Index App (Digital Edwards Index)

An offline-first, cross-reference ledger for text-critical Bible study, inspired by the 18th-century "Miscellanies" indexing system of theologian Jonathan Edwards. 

This standalone application bridges the gap between deep analog study in physical books and the unlimited storage and search capabilities of a relational database. It is designed for bibliophiles, scholars, and researchers who compare text variations across multiple physical volumes (such as Protestant, Catholic, or Orthodox study Bibles).

The first version of the prototype is based on DevExpress and contains a client contacting the hosted server. That prototype can be tried out without owning a DevExpress license as I made a release available.

If you want to install your own local network version (LAN), you also need the remaining server components and configure them properly. The prebuilt server components including a client will work locally out of the box. To enable LAN networking, you need to provide your SSL certificates and configure your LAN setup.

The complete client and server components are available at a little cost only or you have a license for DevExpress and build it yourself.

The complete iso file will be available soon.

You can download the client for the hosted version here https://sourceforge.net/projects/lbdmf/files/EdwardsIndexAppIso/

To build the code, you also need the [lbDMF-CAB-DevExpress-Generator-Compilation](https://sourceforge.net/projects/lbdmf/files/CodeGenerators/lbDMF-CAB-DevExpress-Generator-Compilation-NetFramework40-1.3.6.exe/download) and optionally configure the main xslt template

---

## 📜 The Concept: Jonathan Edwards 2.0

In the 1700s, Jonathan Edwards used a highly structured, numbered indexing system to link brief margin notes in his Bible to a set of expansive, chronological notebooks called his *Miscellanies*. 

**The Digital Edwards Index App** modernizes this brilliant workflow by solving its two greatest historical limitations: space constraints and cross-linking overhead.

### 🏷️ The Hardware Bridge: Zerstörungsfreie QR-Post-its
To protect delicate, paper-thin Bible pages (*Scriptext*), this app utilizes a zero-damage physical-digital link:
1. **Generate:** In future the app will generate compact, high-resolution QR codes mapped to unique entry IDs (e.g., `A001`, `A002`).
2. **Print:** Print the codes onto standard 12mm or 15mm permanent label tape using a budget-friendly desktop thermal transfer printer (like a Brother P-touch CUBE or NIIMBOT M2).
3. **Layer:** Place the permanent labels onto removable **Post-it Page Markers (15mm x 50mm)**. 
4. **Index:** Attach the Post-it to the outer edge of your Bible page as a flag. Your text and margins remain 100% untouched and undamaged. 
5. **Scan:** Scan the flag with your smartphone or a cheap USB barcode scanner to instantly pull up your entire digital note history for that exact topic.

---

## 🏗️ Technical Architecture & Powerhouse

The Digital Edwards Index App will be built as a lightweight, lightning-fast, offline-first desktop application. It explicitly rejects closed cloud ecosystems, ensuring your life's work of study remains fully local, private, and un-degradable.

* **Database Backend:** Will be local SQLite database for rapid relational queries, tracking many-to-many relationships between specific themes, unique Marker IDs, and infinite textual annotations across 20+ different Bible volumes.
* **Graphical User Interface:** Will also be built (in addition to the DevExpress C# prototype) natively using the modern **wxWidgets 3.2+** toolkit for a fast, responsive user experience.
* **Input Engine:** Optimized for rapid "Keyboard Wedge" emulated input from standard hardware scanners—listening for automated carriage returns to instantly load records.

### 🚀 Powered by lbdmf
This application was entirely engineered and generated using **lbdmf (Distributed Multiplatform Framework)**. 

`lbdmf` is a mature, robust **Model-Driven Software Development (MDSD)** framework actively maintained since 2000. By defining the relational schema of this theological ledger in formal models, the core C++ application classes, database bindings, and serialization layers were cleanly generated using `lbdmf`'s built-in **XSLT Code Generation engine**. The modern 64-bit architecture and flawless multi-platform compilation of this app stand as a direct testament to the engineering capabilities of the underlying `lbdmf` ecosystem.

---

## 🛠️ Getting Started (MVP Features)
* **Master Ledger:** Create and manage unique, alphanumeric Index IDs (`A001` - `Z999`).
* **Multi-Volume Mapping:** Bind a single Index ID to multiple distinct physical book coordinates (Book, Chapter, Vers, Page, Variant).
* **Batch Printing:** Export lists of generated IDs directly into standard label-printing formats.
* **Fast-Scan Input:** Keep a single field focused for instant smartphone/hardware scanning.

## The first result after setting up and getting things from tools again working
Here is the initial UML model I have created (with later made extensions regarding masterdetail_action stereotype and named relation):

![UML Class Diagram](Images/UMLModel.png)

And here is the running application with the new IndexMarker drop down UML model element in action:

![Running Application Architecture](Images/Running%20app.png)

The Theme table showing the annotations detail table that is modeled by the masterdetail_action stereotype and named relation:

![The Theme table](Images/Theme.png)

Here you see some other affected views showing tables and related tables or dropdown elements by the aforementioned stereotype and named relation:

![The Annotatioooon table](Images/Annotation.png)

The IndexMarker table showing the related annotations:

![The IndexMarker table showing the related annotations](Images/IndexMarker_Annotation.png)

The IndexMarker table showing the related book coordinates:

![The IndexMarker table showing the related book coordinates](Images/IndexMarker_BookCoordinate.png)

Interestingly is a COCOMO [calculation](https://openhub.net/p/EdwardsIndexApp/estimated_cost) that seems to be very off. Today it only tells that in an earlyer time when the COCOMO calculation model was implemented, much more time was needed to implement such an application.

![COCOMO numbers](Images/CostEstimation.png)

---
License: Open Source / TBD
Created by lollisoft ([https://github.com](https://github.com/lollisoft))
