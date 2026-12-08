- alias blabla='ls -la' = prikaz blabla ted dela "ls -la" 
  - unalias blabla = vymazat alias 
- history = ukazat historii 
  - -c = vymazat 
- find ./ -name Documents = najit v aktualnim souboru nazev "Documents" 
- 2>/dev/null = chybove hlasky vymazat 
- df -h /bin = ukazat kolik je mista v /bin (-h = zaokrouhlit na MB nebo GB) 
- du –sh /bin = ukazat kolik MB jsou vsechny soubory v bin  
- watch data = kazde 2s spousti prikaz data 
- ps = ukazat bezici procesy 
  - ps aux = vsechny procesy + podrobnosti 
- kill 5851 = operace se sama ukonci s UID 5851 napr. Kalkulacka 
  - kill -9 5851 = system uzavira operaci 
- xcalc = spustit kalkulacku ktera blokuje terminal 
  - xcalc & = neblokuje terminal 
- tar -cvf zaloha.tar /home/sysadmin = vytvorit zalohu
  - tar -xvf zaloha.tar = obsah zalohy
- md5sum zaloha.tar = vypsat hash fajlu
- sh = vstup do shellu
- vypsat aktualni shell nebo bash:
  - echo $0
  - readline /proc/$$/exe
  - echo $SHELL
- nano soubor = vytovrit a/nebo editovat soubor
- bash nebo nano skript.bash :
  - #!/usr/bin/env bash = vzdy na zacatku
  - exit 0 = spravne ukonceni 
  - echo "Ahoj"
  - #komentar
  - res=$1 = zalozit promenu s 1 parametrem
  - cesta=~/ = ulozit cestu /home/sysadmin/
  - bash -x skript.bash = spustit ladeni pro chyby
  - read result = zalozit promenu result = co zada uzivatel
  - if [ "&result" == "ANO" ]; then
    - echo "vysledek: &result"
  - else
    - echo "..."
  - fi  = operace if
  - for (( a=1 ; $a-10 ; a=$a+1 )); 
    - do echo $a 
  - done
  - while true; do 
    - uptime = prikaz linux systemu 
    - sleep 1 = ukoncit cyklus za 1 sekundu
  - done 
- zcat archiv.gz = rozbalit a vypsat obsah zip
- apt update = obnovit nastaveni systemu
- apt install ftp = instalovat ftp
  - ftp 127.0.0.5 = pripojit na server
  - ftp localhost = na localhost
  - systemctl status vsftpd = status konf souboru
  - sudo systemctl disable vsftpd = vypnout ftp, prestane bezet vsak po reboot PC
  - sudo systemctl enable vsftpd = zapnout, vsak kdyz nebezi tak zacne jenom po reboot
  - sudo systemctl start vsftpd = spustit
  - sudo systemctl stop vsftpd = stop
  - sudo systemctl restart vsftpd
  - sudo adduser ftptest = vytvorit usera "ftptest"
- su - ftptest = switchuser
- sudo apt install nginx
  - systemctl status nginx = overit status
  - wget localhost = overit status
- dig cichnovabrno.cz A = DNS zaznam lokalni adresy cichnovabrno.cz s IPv4
  - dig @8.8.8.8 cichnovabrno.cz A = DNS zaznam verejne dostupne adresy
  - dig @8.8.8.8 cichnovabrno.cz AAAA = s IPv6
  - dig @8.8.8.8 cichnovabrno.cz TXT = textove zaznamy
- nslookup -type=AAAA cichnovabrno.cz = DNS zaznamy adresy s IPv6

- sort -r data22.txt = seradit radky souboru v opacnem poradi
- sort -u data22.txt = normalni serazeni, ale jen unikatni radky

- chmod 755 data22.txt = zmenit prava na soubor
- chmod u-rwx data22.txt = "u" znamena vlastnik "-" znamena odebrat prava

- split

- uniq -u data22.txt = vypsat pouze unikatni radky (defaultni)
- uniq -d data22.txt = vypsat pouze opakujici repeated radky

- tr

- nl data22.txt = vypsat ke kazdemu radku jeho cislo
- nl -v5 data22.txt = zacit pocitat od 5 radku

- rev data22.txt = v kazdem radku vypsat pismena obracene
- rev -0 data22.txt = navic jeste otocit samotne radky

- shuf data22.txt = vypsat radky v nahodnem poradi
- shuf -n10 data22.txt = jenom 10 nahodnych radku

- pr -d data22.txt = vypsat soubor jako dokument pro tisk, "-d" udelat mezery mezi radky
- pr -t data22.txt = neukazovat zahlavi, datum, cislo stranky a zapati

- tac data22.txt = vypsat soubor v opacnem poradi, tedy od konce
- sort data22.txt | tac = seradit radky, pomoci grep prepnout na prikaz tac a vypsat obracene
