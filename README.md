# ZIVRA Platform Functional Prototype

The ZIVRA platform was developed as a proof of concept to investigate the standardised exchange and visualisation of movement data from different XR applications, and how this data can help therapists assess the quality of independently performed rehabilitation exercises.

This functional prototype is one of the outcomes of the ZIVRA research project (*Zelfstandig en Intensief trainen Via extended ReAlity*). It was developed to demonstrate the technical feasibility of the platform by integrating XR applications, processing game and movement data, and visualising the results. It was shaped through an iterative human-centred design process involving therapists and rehabilitation patients. For more information about the ZIVRA research project, visit [Publinova](https://publinova.nl/project/zivra-zelfstandig-en-intensief-trainen-via-extended-reality-innovatie-in-cva-revalidatie).

The functional prototype demonstrates:

- **Data integration:** Importing and structuring game and movement data from different XR applications based on the [ZIVRA data standard](https://zivra-backend.azurewebsites.net/docs/e).
- **Movement recording:** Using a web application that allows rehabilitation patients to use their own smartphone as an external camera to record their movements during exercises.
- **Compensation detection and visualisation:** Detecting and visualising compensatory movements based on processed movement data.
- **Therapist dashboard:** Monitoring patients and their progress, viewing training sessions and visualising compensation moments.

Although functional, this prototype is intended for research and demonstration purposes only and is not suitable for clinical use. Integration with hospital information systems (HIS) or electronic patient records (EPDs) has not been implemented and falls outside the scope of this prototype.

### View the prototype
- Deployed version https://salmon-sand-0314ff403.3.azurestaticapps.net/ (see [front-end README](/zivra-platform-frontend) for demo account login details)
- Video on youtube:

[![ZIVRA Platform Functional Prototype](https://img.youtube.com/vi/E20vYjQ6QQk/0.jpg)](https://www.youtube.com/watch?v=E20vYjQ6QQk)

(_Note: The picture-in-picture (PiP) view combining external camera footage and VR environment recordings is a mock-up. In the actual prototype, external camera footage is displayed in a separate tab. VR environment recordings are not yet integrated._)


# Architecture
![ZIVRA Platform Architecture C4 Model](Docs/C4-Architecture-Model.png)

The ZIVRA platform follows a client-server architecture, consisting of a web application, a back-end server, a relational database and cloud storage. It integrates with XR applications through a dedicated plugin that captures and transfers game and movement data to the platform.

The architecture consists of the following software systems:

- **[Front-end web application](/zivra-platform-frontend):** Provides the user interface for patients, therapists and administrators. It supports viewing and recording exercises, monitoring patient progress and visualising movement data.
- **[Back-end server](/zivra-platform-backend):** Handles authentication, business logic, API communication and data persistence. It processes incoming data and provides the information required by the web application.
- **[ZIVRA plugin](/zivra-platform-plugin):** A reusable Unity plugin that enables integration between XR applications and the ZIVRA back-end. It handles movement tracking and API communication, transmitting game and movement data to the platform.
- **[Balloon game](/Balloon-game):** A reference XR game developed in Unity to demonstrate the integration between an XR application, the ZIVRA plugin and the ZIVRA platform.


# Documentation
- [ZIVRA Data Standard and API Documentation](https://zivra-backend.azurewebsites.net/docs/e) 
- [Comprehensive functional and technical documentation](/Docs) 
- To explore or run individual components of the ZIVRA platform, refer to the README file in the corresponding software system directory. These files contain the required prerequisites, setup instructions and guidance for running the software.


# Project Partners

The consortium partners involved in this project are: [Adelante Zorggroep](https://www.adelantegroep.nl/), [HoloMoves](https://holomoves.nl/), [InMotion VR](https://corpusvr.com/), [Sint Maartenskliniek](https://www.maartenskliniek.nl/), [Vogellanden](https://www.vogellanden.nl/), [Windesheim University of Applied Sciences](https://www.windesheim.nl/onderzoek/lectoraten/ict-innovaties-in-de-zorg) and [Zuyd University of Applied Sciences](https://www.zuyd.nl/onderzoek/lectoraten/ondersteunende-technologie-in-de-zorg). 

Additional project partners include [Ergotherapie Nederland](https://ergotherapie.nl/), [Hersenletsel.nl](https://www.hersenletsel.nl/), the [Royal Dutch Society for Physical Therapy (KNGF)](https://www.kngf.nl/) and [Revalidatie Nederland](https://www.revalidatie.nl/).

The project is funded by [Regieorgaan SIA](https://www.sia-projecten.nl/project/zivra-zelfstandig-en-intensief-trainen-via-extended-reality-innovatie-in-cva-revalidatie) through the RAAK-Publiek funding programme.


# License

This project is licensed under the MIT License. You are free to use, copy, modify, merge, publish, distribute, sublicense and/or sell copies of the software, provided that the original copyright notice and license are included. See the [LICENSE](LICENSE.md) file for the full license text.

Third-party dependencies, libraries and assets included in or used by this project may be subject to separate license terms and conditions. Their respective licenses remain applicable and must be respected. An overview of third-party components and their associated licenses is provided in the THIRD-PARTY-LICENSES file in the subfolder of each software system.
A Software Bill of Materials (SBOM) is provided to document the software components and dependencies used in this project. See the SBOM.json file in the subfolder of each software system for details.


# Acknowledgements

The development of this prototype was made possible through the contributions of:

- Windesheim ICT Future Technologies students (Sept. 2024 - Jan. 2025)
  - Klaas Harm Brand, Yakub Gezginci, Ji Min Kim, Aysu Sevinc
- Windesheim ICT Quality in Software Development students (Nov. 2024 - Jan. 2025)
  - Matthijs Houtsma, Quincy van de Kaa, Maarten van Keulen, Justin Korzelius, Reno Lazara, Lennart Okken, Daphne Paterek, Long Pham, Thijmen Tang, Rick de Wit
- Windesheim ICT Mobile Solutions students (Feb. 2025 - June 2025)
  - Boyun Kim, Joery Disselhof, Sam Harke, Tim Meijer, Guus Nijhuis 
- Windesheim ICT Mobile & Web Solutions students (Sept. 2025 - Jan. 2026)
  - Enrique Boven, Guillaume Cuenot, Leon de Jager, Dinand van Klingeren
- Windesheim ICT Mobile & Web Solutions students (Feb. 2026 - June 2026)
  - Lisa Gerrits, Joey Hofman, Zara Klaren, Chengcheng Lu, Vireakyuth Oeurn, Guus Wolters

We also thank all participating therapists, rehabilitation patients and project partners for their valuable input and feedback throughout the design and development process.

# Contributing

Contributions, suggestions and improvements are welcome. If you would like to contribute to this project, please open an issue to discuss proposed changes before submitting a pull request.

Please ensure that contributions:
- Are relevant to the purpose and scope of the ZIVRA platform.
- Include appropriate documentation where necessary.
- Do not introduce personal or identifiable patient data.
- Respect the licenses of third-party dependencies and assets.

By submitting a contribution, you agree that it may be distributed under the project's MIT License.