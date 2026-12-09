# 2026-12-08 (bugs list 41): timeout takes the signal names and numbers GNU's does and refuses the rest in its words,
# status 125, running nothing: a name in any case, with or without SIG, the aliases EXIT, IOT, CLD, POLL, RTMIN+N and
# RTMAX-N within the real-time range; a number 0-64 but 32 and 33. It took any name, ran the command and stopped it as
# TERM would. Expected: GNU's timeout 8.32 under WSL, LC_ALL=C (straight quotes, as C#Bash's messages).
for s in BOGUS 99 65 64 0 32 33 int sigint SIGINT Int RTMIN RTMIN+2 RTMIN+30 RTMIN+31 RTMAX-1 RTMAX-30 RTMAX-31 \
		STKFLT IOT CLD POLL EXIT exit 02 '' -2 +2 0x2 ' 2' SIG UNUSED; do
	timeout -s "$s" 5 true 2>&1; echo "[$s] $?"
done
timeout -s BOGUS 5 echo ran 2>/dev/null; echo "BOGUS ran nothing: $?"
timeout --signal=nope 5 true 2>&1; echo "--signal=nope: $?"
